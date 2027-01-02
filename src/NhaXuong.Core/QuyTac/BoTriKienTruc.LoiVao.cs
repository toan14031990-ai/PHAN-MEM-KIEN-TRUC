using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Cửa kính lối vào thay cửa cuốn ở mặt tiền, và dải văn phòng sau mặt tiền của xưởng nhiều tầng.</summary>
    public sealed partial class BoTriKienTruc
    {
        public const string VatLieuCuaLoiVao = "Cửa đi kính 2 cánh khung nhôm, kính cường lực 12 mm";
        /// <summary>Ô kính hai bên và phía trên cửa lối vào; cùng tiền tố với <see cref="VatLieuKinhMatTien"/> nên vẽ cùng kiểu vách kính.</summary>
        public const string VatLieuKinhLoiVao = "Vách kính mặt tiền khung nhôm ở lối vào, kính an toàn 8,38 mm";
        private const double RongCuaLoiVao = 2400, RongCuaDoi = 1600, CaoCuaLoiVao = 3000, CaoLoiVao = 4000, KheLoiVao = 100;

        /// <summary>Bỏ cửa cuốn tự đặt ở mặt tiền, đặt cụm cửa kính vào ô tường gần giữa nhất. Hai mặt dọc chưa có cửa cuốn thì dời các cửa đó sang.</summary>
        private void CuaKinhLoiVao(BoTriCuaTuDong cfg, bool theoMau, string nguon)
        {
            const string o = "kienTruc.cuaMatTien";
            if (_kt.CuaMatTien != CuaMatTien.CuaKinh) return;
            if (_kq.VungVanPhong != null) { _tb.ThongTin(o, "Nhà có khối văn phòng riêng, đã có cửa kính ở khối văn phòng, nên cửa cuốn của xưởng giữ nguyên."); return; }
            // Mặt tiền luôn là đầu hồi: có dải văn phòng thì là trục 1, không thì đầu hồi nhiều cửa cuốn hơn.
            var m = _mat.Where(x => !x.TheoX).OrderByDescending(x => _kt.VanPhongTang != null && x.N.X > 0 ? 100 : _kq.Cua.Count(c => c.LaCuaXe && c.Tang == 1 && c.Tuong?.Truc == x.Truc)).First();
            var bo = _kq.Cua.Where(c => c.Tang == 1 && c.Loai == LoaiCua.CuaCuon && c.Tuong?.Truc == m.Truc && c.GianGoc is { } g && !_kt.DoiCuaCuon.Any(d => d.Truc == g.Truc && d.TuTruc == g.TuTruc)).ToList();
            var tranh = bo.ToList();
            bool Trong(double a, double b) => !VuongBuongThang(m, a, b) && !_kq.Cua.Any(c => c.Tang == 1 && !tranh.Contains(c) && c.Tuong?.Truc == m.Truc && DocTuong(c.Tuong, c.Tam) > a && DocTuong(c.Tuong, c.Tam) < b);
            var cacO = Enumerable.Range(0, TrucGian(m).Count - 1).SelectMany(g => OTrongGian(m, g)).ToList();
            double giua = (cacO[0].A + cacO[cacO.Count - 1].B) / 2;
            foreach (var (a, b) in cacO.OrderBy(q => Math.Abs((q.A + q.B) / 2 - giua)).ThenByDescending(q => q.B - q.A))
            {
                var w = TuongMat(m, (a + b) / 2); if (w == null || !Trong(a, b)) continue;
                var (fa, fb) = KhoangTrong(w, a, b);
                double r = Math.Min(7000, LamXuong100(fb - fa - (FullKinh ? 0 : 2 * HoKinhTien))), dinh = Math.Min(CaoLoiVao, DinhCuaToiDa(1, false));
                if (r < 1800 || dinh < 2200) continue;
                double s = TamO(a, b, fa, fb, r), rc = Math.Min(RongCuaLoiVao, r), ben;
                // Đủ rộng thì hai bộ cửa hai cánh cạnh nhau, mỗi cánh vẫn nhẹ như cửa thường.
                bool doi = (r - 2 * RongCuaDoi - KheLoiVao) / 2 - KheLoiVao >= 400;
                if (doi) rc = 2 * RongCuaDoi + KheLoiVao;
                ben = (r - rc) / 2 - KheLoiVao;
                bool coTren = dinh - CaoCuaLoiVao - KheLoiVao >= 500;
                double cao = coTren ? CaoCuaLoiVao : Math.Min(dinh, 3000);
                if (ben < 400) { ben = 0; r = rc; }

                foreach (var c in bo) _kq.Cua.Remove(c);
                _kq.Cua.RemoveAll(c => c.TuDong && c.Tuong?.Truc == m.Truc && c.Nguon.EndsWith(NguonTrenCuaCuon, StringComparison.Ordinal));
                _gianCuon.RemoveWhere(g => g.M.Truc == m.Truc && bo.Any(c => c.GianGoc == (m.Truc, TrucGian(m)[g.Gian].Ten)));

                string ng = nguon + " (cửa kính lối vào)";
                CumCuaKinh(w, s, r, rc, ben, cao, dinh, coTren, ng, doi);

                DoiCuonSangHong(cfg, theoMau, nguon, bo);
                _tb.ThongTin(o, $"Mặt tiền trục {m.Truc}: cửa kính lối vào {(doi ? $"2 bộ {RongCuaDoi:0}" : $"{rc:0}")}×{cao:0} mở ra ngoài. Cửa cuốn ở {string.Join(", ", _kq.Cua.Where(c => c.Loai == LoaiCua.CuaCuon && c.Tang == 1).Select(c => c.Tuong!.Truc).Distinct().Select(t => "trục " + t))}.");
                return;
            }
            _tb.CanhBao(o, "Mặt tiền không còn ô tường nào đủ rộng cho cửa kính lối vào, giữ cửa cuốn.");
        }

        /// <summary>Cửa kính hai cánh, ô kính hai bên và phía trên, tam cấp ngoài cửa.</summary>
        private void CumCuaKinh(TuongDinhVi w, double s, double r, double rc, double ben, double cao, double dinh, bool coTren, string ng, bool doi = false)
        {
            CuaDinhVi Cua(double tam, double rong) { var c = TaoCua(LoaiCua.CuaDi2Canh, rong, cao, 0, w, tam, 1, ng, true, HuongMoCua.RaNgoai, vatLieu: VatLieuCuaLoiVao); c.LaLoiVao = true; return c; }
            double lech = doi ? (RongCuaDoi + KheLoiVao) / 2 : 0;
            var cua = Cua(s - lech, doi ? RongCuaDoi : rc); if (doi) Cua(s + lech, RongCuaDoi);
            void Kinh(double tam, double rong, double bau, double h) => TaoCua(LoaiCua.CuaSo, rong, h, bau, w, tam, 1, ng, true, vatLieu: VatLieuKinhLoiVao).LaLoiVao = true;
            if (ben > 0) foreach (int phia in new[] { -1, 1 }) Kinh(s + phia * (rc / 2 + KheLoiVao + ben / 2), ben, 0, cao);
            if (coTren) Kinh(s, r, cao + KheLoiVao, dinh - cao - KheLoiVao);

            var ra = w.PhapTuyenTrong * -1; var goc = cua.Tam + w.Huong * lech + ra * (w.Day / 2);
            double caoSan = Math.Max(0, -(_kt.Nen?.CotNgoaiNha ?? _q.NenNgoaiNha.CotNgoaiNha)); int soBac = Math.Max(1, (int)Math.Ceiling(caoSan / 170));
            var tc = new TamCapDinhVi { HuongLen = w.PhapTuyenTrong, Cua = cua, SoBac = soBac, CaoBac = caoSan / soBac };
            double nua = r / 2 + 300, sau = tc.SauChieuNghi + tc.SoBac * tc.RongBac;
            tc.Bien.AddRange(new[] { goc - w.Huong * nua, goc + w.Huong * nua, goc + w.Huong * nua + ra * sau, goc - w.Huong * nua + ra * sau });
            _kq.TamCap.Add(tc);
        }

        private void DoiCuonSangHong(BoTriCuaTuDong cfg, bool theoMau, string nguon, List<CuaDinhVi> bo)
        {
            var hong = _mat.Where(x => x.TheoX).ToList();
            if (_kq.Cua.Any(c => c.Loai == LoaiCua.CuaCuon && c.Tang == 1 && hong.Any(h => h.Truc == c.Tuong?.Truc))) return;
            int buoc = _l.TrucNgangChinh.Count() - 1, i = 0;
            foreach (var c in bo)
            {
                // Lần lượt hai bên hông, bước gần giữa nhà trước.
                var cho = Enumerable.Range(0, buoc).Where(g => !(_kt.VanPhongTang != null && g < _kt.VanPhongTang.SoBuoc)).OrderBy(g => Math.Abs(g - (buoc - 1) / 2.0));
                var mat = i++ % 2 == 0 ? hong : Enumerable.Reverse(hong).ToList();
                if (!mat.SelectMany(h => cho.Select(g => (M: h, G: g))).Any(q => !_gianCuon.Contains(q) && DatCuonVaoGian(cfg, q.M, q.G, null, 3000, theoMau, nguon, c.GianGoc!.Value, out _) == null))
                    _tb.CanhBao("kienTruc.cuaMatTien", "Một cửa cuốn bỏ ở mặt tiền không tìm được chỗ trên hai mặt bên.");
            }
        }

        // ───────────────────────────── văn phòng trên sàn xưởng nhiều tầng ─────────────────────────────

        private static readonly string[][] TenPhongTang =
        {
            new[] { "SẢNH LỄ TÂN", "PHÒNG KINH DOANH", "PHÒNG TIẾP KHÁCH" },
            new[] { "PHÒNG GIÁM ĐỐC", "PHÒNG KẾ TOÁN", "PHÒNG KỸ THUẬT" },
            new[] { "PHÒNG HỌP", "PHÒNG HÀNH CHÍNH", "PHÒNG NHÂN SỰ" },
        };

        private void DungVanPhongTang()
        {
            const string p = "kienTruc.vanPhongTang";
            if (_kt.VanPhongTang is not { } vp) return;
            if (NT is not { } nt || _kq.NhieuTang == null) { _tb.CanhBao(p, "Dải văn phòng theo tầng chỉ dùng cho xưởng nhiều tầng."); return; }
            var ngang = _l.TrucNgangChinh.ToList(); var doc = _l.TrucDocChinh.ToList();
            if (vp.SoBuoc < 1 || vp.SoBuoc >= ngang.Count - 1) { _tb.Loi(p + ".soBuoc", $"Chiều sâu dải văn phòng phải từ 1 đến {ngang.Count - 2} bước cột."); return; }
            if (vp.SoTang < 1 || vp.SoTang > nt.SoTang) { _tb.Loi(p + ".soTang", $"Số tầng có văn phòng phải từ 1 đến {nt.SoTang}."); return; }
            double x1 = ngang[vp.SoBuoc].ToaDo;
            if (_kq.NhieuTang.Buong.Any(b => b.X0 < x1 - 1)) { _tb.CanhBao(p, "Buồng thang nằm trong dải văn phòng sau mặt tiền, đã bỏ dải văn phòng. Dời buồng thang vào trong hoặc giảm chiều sâu dải."); return; }
            const double day = DayVachWc; int nhip = doc.Count - 1, giua = nhip / 2, thu = 0;
            for (int t = 1; t <= vp.SoTang; t++)
            {
                double cao = (t < nt.SoTang ? nt.CaoTang(t) : _ct.KhoiNha.CaoDoDinhCot - nt.CaoDoSan(t)) - (t < nt.SoTang ? _kq.NhieuTang.DaySan : 0);
                TuongDinhVi Vach(string so, Diem2 a, Diem2 b, string truc)
                {
                    var w = new TuongDinhVi { Ma = $"VP-T{t}-{so}", Loai = LoaiTuong.VachNgan, Truc = truc, Dau = a, Cuoi = b, PhapTuyenTrong = (b - a).DonVi.Xoay90, Day = day, VatLieu = VatLieuCat.Block, CaoXay = cao, TangTu = t, TangDen = t, Nguon = p };
                    _kq.Tuong.Add(w); return w;
                }
                double yA = MatTrongBao(_mat[0]), yB = MatTrongBao(_mat[1]), xA = -bc + _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && !w.Ngang && w.Dau.X < L / 2).Select(w => w.Day).DefaultIfEmpty(0).Max();
                var sau = Vach("N", new Diem2(x1, yA), new Diem2(x1, yB), ngang[vp.SoBuoc].Ten);
                for (int j = 1; j < nhip; j++) Vach($"{j}", new Diem2(xA, doc[j].ToaDo), new Diem2(x1 - day / 2, doc[j].ToaDo), doc[j].Ten);
                // Nhịp giữa nhận phòng chính của tầng (tầng 1 là sảnh, thẳng cửa kính lối vào).
                var ten = TenPhongTang[Math.Min(t, TenPhongTang.Length) - 1]; int phu = 0;
                for (int j = 0; j < nhip; j++)
                {
                    int k = j == giua ? 0 : 1 + phu++;
                    string tenP = thu < vp.TenPhong.Count && !string.IsNullOrWhiteSpace(vp.TenPhong[thu]) ? vp.TenPhong[thu].Trim() : k < ten.Length ? ten[k] : $"VĂN PHÒNG {t}.{j + 1}";
                    thu++;
                    _kq.Phong.Add(new PhongDinhVi { Ten = tenP, Tang = t, X0 = 0, X1 = x1, Y0 = doc[j].ToaDo, Y1 = doc[j + 1].ToaDo });
                    var (fa, fb) = KhoangTrong(sau, doc[j].ToaDo + day, doc[j + 1].ToaDo - day);
                    double r = Math.Min(j == giua && t == 1 ? 1800 : 1000, LamXuong100(fb - fa));
                    if (r < 800) continue;
                    var c = TaoCua(r >= CuaDinhVi.RongHaiCanh ? LoaiCua.CuaDi2Canh : LoaiCua.CuaDi1Canh, r, 2200, 0, sau, Lam50((fa + fb) / 2), t, p + $" (cửa {tenP})", true);
                    c.ViTri = $"{(t > 1 ? $"tầng {t}, " : "")}{tenP}";
                }
            }
        }
    }
}
