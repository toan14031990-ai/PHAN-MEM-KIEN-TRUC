using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Cửa người dùng xóa, thêm, đổi loại, chọn số ô kính trên khung xem trước.</summary>
    public sealed partial class BoTriKienTruc
    {
        internal const string NguonThemCua = "kienTruc.themCua";
        private const string KhoaLoiVao = "loiVao";
        /// <summary>Tam cấp của cửa đã xóa, để cửa thay vào đúng chỗ đó dùng lại.</summary>
        private readonly Dictionary<string, List<TamCapDinhVi>> _tamCapCu = new();

        /// <summary>Đặt khoá ổn định cho mọi cửa tự bố trí trên tường. Cửa sổ, louver ghi theo mặt tường, trục đầu gian, tầng, cách bố trí rồi thứ tự trong gian,
        /// nên đổi kích thước nhà vẫn chỉ đúng cửa. Chạy trước khi xóa, thêm để thứ tự không đổi theo các chỗ sửa.</summary>
        private void GanKhoaRieng()
        {
            foreach (var c in _kq.Cua.Where(c => c.TuDong && c.Tuong != null)) c.KhoaRieng = c.LaLoiVao ? KhoaLoiVao : c.Khoa;
            string Gian(CuaDinhVi c)
            {
                var w = c.Tuong!; double s = DocTuong(w, c.Tam);
                int mat = w.Loai == LoaiTuong.BaoChe ? _mat.FindIndex(m => m.Truc == w.Truc && m.TheoX == w.Ngang) : -1;
                string truc = (w.Ngang ? _l.TrucNgangChinh : _l.TrucDocChinh).Where(t => t.ToaDo <= s + 0.5).OrderBy(t => t.ToaDo).LastOrDefault()?.Ten ?? "0";
                return $"{(c.Loai == LoaiCua.CuaSo ? "cs" : c.Loai == LoaiCua.Louver ? "lv" : "cua")}/{(mat >= 0 ? ((MatNha)mat).ToString() : w.Truc != "" ? w.Truc : w.Ma)}/{truc}/T{c.Tang}/{c.Nguon}";
            }
            foreach (var g in _kq.Cua.Where(c => c.TuDong && c.Tuong != null && c.KhoaRieng == "").GroupBy(Gian).ToList())
            {
                int thu = 0;
                foreach (var c in g.OrderBy(c => Math.Round(c.CaoDoBau)).ThenBy(c => DocTuong(c.Tuong!, c.Tam))) c.KhoaRieng = $"{g.Key}/{++thu}";
            }
        }

        private void BoCua(List<CuaDinhVi> bo, Func<CuaDinhVi, bool> conChoLayLai)
        {
            if (bo.Count == 0) return;
            _kq.Cua.RemoveAll(bo.Contains);
            foreach (var c in bo)
            {
                var tc = _kq.TamCap.Where(t => t.Cua == c).ToList();
                if (tc.Count > 0 && c.KhoaRieng != "") _tamCapCu[c.KhoaRieng] = tc;
                _kq.TamCap.RemoveAll(tc.Contains);
                if (conChoLayLai(c)) _kq.CuaDaXoa.Add(c);
            }
            _cuaDaBo.AddRange(bo);
        }
        /// <summary>Mọi cửa bị bỏ theo ý người dùng, kể cả cửa đã có cửa khác thay chỗ.</summary>
        private readonly List<CuaDinhVi> _cuaDaBo = new();

        private void ApXoaCua()
        {
            var khoa = new HashSet<string>(_kt.XoaCua); var thay = new HashSet<string>(_kt.ThemCua.Select(t => t.ThayCho ?? ""));
            if (khoa.Count > 0) BoCua(_kq.Cua.Where(c => c.KhoaRieng != "" && khoa.Contains(c.KhoaRieng)).ToList(), c => !thay.Contains(c.KhoaRieng));
            if (_kt.Cua.Any(c => c.Xoa)) BoCua(_kq.Cua.Where(c => DoiCuaXuong.ChiSoKhaiBao(c) is int i && _kt.Cua[i].Xoa).ToList(), _ => true);
        }

        private void XoaCuaSuaTay()
        {
            if (_kt.SuaTay?.Cua is { } ds && ds.Any(s => s.Moi?.Xoa == true)) BoCua(_kq.Cua.Where(c => DoiCuaXuong.ChiSoSuaTay(c) is int i && ds[i].Moi?.Xoa == true).ToList(), _ => true);
        }

        private void DatCuaThem()
        {
            for (int i = 0; i < _kt.ThemCua.Count; i++)
            {
                var t = _kt.ThemCua[i]; string o = $"{NguonThemCua}[{i}]";
                if (t.Rong <= 0 || t.Cao <= 0 || t.Loai == LoaiCua.CuaTroi) { _tb.Loi(o, "Cửa thêm trên mặt bằng cần loại cửa trên tường, bề rộng và chiều cao lớn hơn 0."); continue; }
                double? x = _l.TrucNgang.FirstOrDefault(q => q.Ten == t.TrucX)?.ToaDo + t.CachX, y = _l.TrucDoc.FirstOrDefault(q => q.Ten == t.TrucY)?.ToaDo + t.CachY;
                TuongDinhVi? w = null; double s = 0;
                if (t.Mat is { } mat)
                {
                    var m = _mat[(int)mat];
                    if ((m.TheoX ? x : y) is double d)
                    {
                        s = d;
                        w = _kq.Tuong.Where(q => q.Loai == LoaiTuong.BaoChe && q.Truc == m.Truc && q.Ngang == m.TheoX && q.CoTang(t.Tang)).FirstOrDefault(q => q.ThamSo(Tren(q, s)) is var v && v >= 0 && v <= q.ChieuDai);
                    }
                }
                else if (x is double px && y is double py)
                {
                    var p = new Diem2(px, py);
                    w = _kq.Tuong.Where(q => q.Ngang == t.Ngang && q.CoTang(t.Tang) && Math.Abs(q.KhoangCachPhapTuyen(p)) <= 400 && q.ThamSo(p) >= 0 && q.ThamSo(p) <= q.ChieuDai).OrderBy(q => Math.Abs(q.KhoangCachPhapTuyen(p))).FirstOrDefault();
                    s = t.Ngang ? px : py;
                }
                if (w == null)
                {
                    if (!t.Xoa) _tb.CanhBao(o, $"{DoiCuaXuong.TenLoaiCua(t.Loai)} thêm ở tầng {t.Tang}, gần trục {t.TrucX}-{t.TrucY}: nhà hiện không còn tường ở chỗ đó nên chưa đặt được. Cửa vẫn giữ trong phương án, có tường lại thì cửa hiện lại.");
                    continue;
                }
                var c = TaoCua(t.Loai, t.Rong, t.Cao, t.Bau, w, s, t.Tang, o, false, t.HuongMo, t.BanLe, t.VatLieu, canh: t.SoCanh, chatLieu: t.ChatLieu);
                c.SoO = t.SoO;
                if (t.Xoa) { BoCua(new List<CuaDinhVi> { c }, _ => true); continue; }
                if (t.ThayCho is { } cu && c.LaCuaDi && _tamCapCu.TryGetValue(cu, out var tamCap) && tamCap[0].Cua is { } cuaCu && cuaCu.Tuong == w && (cuaCu.Tam - c.Tam).DoDai < cuaCu.Rong)
                    foreach (var tc in tamCap) { tc.Cua = c; tc.Bien = tc.Bien.Select(q => q + (c.Tam - cuaCu.Tam)).ToList(); _kq.TamCap.Add(tc); }
                // Cửa đi người dùng đặt vào chỗ cửa sổ tự bố trí thì cửa sổ nhường chỗ; bỏ cửa đi thì cửa sổ tự có lại.
                if (c.LaCuaDi)
                {
                    int bot = _kq.Cua.RemoveAll(q => q != c && q.TuDong && !q.LaLoiVao && q.Loai is LoaiCua.CuaSo or LoaiCua.Louver && q.Tuong == w && q.Tang == c.Tang && Math.Abs(q.T - c.T) < (q.Rong + c.Rong) / 2 + 50
                        && q.CaoDoBau < c.CaoDoBau + c.Cao + 50 && c.CaoDoBau < q.CaoDoBau + q.Cao + 50);
                    if (bot > 0) _tb.ThongTin(o, $"{DoiCuaXuong.TenLoaiCua(c.Loai)} thêm ở {c.ViTri}: bỏ {bot} cửa sổ tự bố trí nằm đúng chỗ này.");
                }
                if (c.Tang > 1 && c.LaCuaDi && w.Loai == LoaiTuong.BaoChe && t.ThayCho == null) _tb.CanhBao(o, $"{DoiCuaXuong.TenLoaiCua(c.Loai)} thêm ở {c.ViTri} mở thẳng ra ngoài ở tầng {c.Tang}: cần ban công, sàn đón hoặc lan can chắn ngã.");
            }

            static Diem2 Tren(TuongDinhVi q, double s) => q.Ngang ? new Diem2(s, q.Dau.Y) : new Diem2(q.Dau.X, s);
        }

        /// <summary>Số ô kính: chọn riêng cho cửa, không thì theo mẫu cửa sổ chung của nhà. Vách kính mặt tiền, cụm cửa kính lối vào chia ô theo cách của chúng.</summary>
        private void ApSoO()
        {
            foreach (var c in _kq.Cua)
            {
                if (!DoiCuaXuong.ChonSoODuoc(c)) { c.SoO = null; continue; }
                c.SoO ??= (c.KhoaRieng != "" ? _kt.KieuCua.FirstOrDefault(k => k.Cua == c.KhoaRieng)?.SoO : null) ?? _kt.MauCua.CuaSo.SoO;
                if (c.SoO is { } n && c.LaLoiVaoTrenCao && !LoiVaoTrenCao.DatKichThuoc(c.CaoDoBau, c.Rong, c.Cao, false, (int)n))
                {
                    NhacKieu("kienTruc.mauCua.cuaSo", $"Cửa sổ {c.Rong:0}×{c.Cao:0} làm lối vào từ trên cao cho chữa cháy: chia {(int)n} ô thì mỗi ô không đủ rộng 850 mm (QCVN 06:2022/BXD, 6.3.4), nên các cửa này giữ cách chia ô cũ.", true);
                    c.SoO = null;
                }
            }
        }

        /// <summary>Cửa đã xóa hoặc đã thay làm thiếu lối ra phòng, chiếu sáng thang, lối vào chữa cháy, thông gió. Số lối thoát nạn xem <see cref="DoiCuaXuong.LoiThoatNan"/>.</summary>
        private void NhacCuaDaXoa()
        {
            const string o = "kienTruc.xoaCua";
            if (_cuaDaBo.Count == 0) return;
            if (_kq.CuaDaXoa.Count > 0) _tb.ThongTin(o, $"Đã xóa {_kq.CuaDaXoa.Count} cửa theo ý người dùng. Lấy lại: bấm nút \"Sửa cửa\" trên khung xem rồi bấm vào khung đỏ.");
            var phong = _kq.Phong.Where(r => !r.MoRaHanhLang).ToList();
            static bool Sat(CuaDinhVi c, PhongDinhVi r) => c.Tang == r.Tang && new[] { 1, -1 }.Any(k => { var p = c.Tam + c.PhapTuyenTrong * (k * (c.Day / 2 + 300)); return p.X > r.X0 && p.X < r.X1 && p.Y > r.Y0 && p.Y < r.Y1; });
            foreach (var r in phong.Where(r => _cuaDaBo.Any(c => c.LaCuaDi && Sat(c, r)) && !_kq.Cua.Any(c => c.LaCuaDi && Sat(c, r))))
                _tb.CanhBao(o, $"{r.Ten} (tầng {r.Tang}) không còn cửa ra vào nào.");
            foreach (var c in _cuaDaBo.Where(c => c.LaLoiVaoTrenCao).GroupBy(c => (c.Tang, c.Tuong!.Truc)))
                if (c.Count(q => !_kq.Cua.Any(n => n.LaLoiVaoTrenCao && n.Tang == q.Tang && n.Tuong == q.Tuong && Math.Abs(n.T - q.T) < 1500)) is var mat and > 0)
                    _tb.CanhBao(o, $"Trục {c.Key.Truc} tầng {c.Key.Tang}: đã bỏ {mat} cửa sổ làm lối vào từ trên cao cho chữa cháy (QCVN 06:2022/BXD, 6.3). Cần lấy lại hoặc bố trí lối vào khác cách nhau không quá 20 m.");
            foreach (var b in _kq.NhieuTang?.Buong.Where(b => !b.LaThangMay) ?? Enumerable.Empty<BuongThangDinhVi>())
                foreach (int t in _cuaDaBo.Where(c => LaCuaSoBuongThang(c, b)).Select(c => c.Tang).Distinct())
                    if (_kq.Cua.Where(c => c.Tang == t && LaCuaSoBuongThang(c, b)).Sum(c => c.Rong * c.Cao) / 1e6 * QuyTacNhieuTang.TyLeKinhCuaSo is var dt && dt < QuyTacNhieuTang.KinhBuongThangToiThieu)
                        _tb.CanhBao(o, $"Buồng thang {b.Ma} tầng {t}: ô kính còn {dt:0.0} m², cần ≥ {QuyTacNhieuTang.KinhBuongThangToiThieu:0.0} m² mỗi tầng ({QuyTacNhieuTang.NguonKinhThang}).");
            foreach (var r in _kq.Phong.Where(r => r.LaWc))
                if (_cuaDaBo.Any(c => c.Loai is LoaiCua.CuaSo or LoaiCua.Louver && Sat(c, r)) && !_kq.Cua.Any(c => c.Loai is LoaiCua.CuaSo or LoaiCua.Louver && Sat(c, r)))
                    _tb.CanhBao(o, $"{r.Ten} (tầng {r.Tang}) không còn ô thoáng ra ngoài, cần quạt hút.");
        }
    }
}
