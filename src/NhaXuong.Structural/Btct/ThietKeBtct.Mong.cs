using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.ThietKeThep;

namespace NhaXuong.Structural.Btct
{
    public sealed partial class ThietKeBtct
    {
        /// <summary>Kết quả móng theo loại cột (ghi vào ketCau.mong).</summary>
        public Dictionary<LoaiCot, KetQuaMong> MongTheoLoaiCot { get; } = new();

        private LoaiCot? LoaiCotCua(SoDoKhung k, PhanTuTinh p) => p.Loai switch
        {
            "Cot" => ThuocNhom("CotBien", k, p) ? LoaiCot.Bien : LoaiCot.Giua,
            "CotHoi" => LoaiCot.Hoi,
            "CotVanPhong" => LoaiCot.VanPhong,
            _ => null,
        };

        private static string TenLoaiCot(LoaiCot l) => l switch { LoaiCot.Bien => "cột biên", LoaiCot.Giua => "cột giữa", LoaiCot.Hoi => "cột hồi", _ => "cột văn phòng" };

        /// <summary>Chân cột thép (bản đế, bu lông neo) theo loại cột – ghi vào ketCau.chanCotThep.</summary>
        public Dictionary<LoaiCot, KetQuaChanCot> ChanCotTheoLoaiCot { get; } = new();

        /// <summary>Tự hạ đáy móng không quá mức này, mm: sâu hơn thì hố đào lớn, để kỹ sư chọn giải pháp.</summary>
        private const double SauMongTuHaToiDa = 3000;
        /// <summary>Chiều sâu đáy móng nhỏ nhất để mọi chân cột thép có phương án, mm; null khi không cần hoặc không tìm được.</summary>
        private double? _sauMongCan;

        /// <summary>Tính bản đế, bu lông neo cho mỗi loại cột thép theo phản lực mọi tổ hợp tính toán của mọi khung.</summary>
        private void ThietKeChanCot()
        {
            var kc = M.KetCau;
            var ch = CauHinhThietKeThep.MacDinh();
            var tai = new Dictionary<LoaiCot, List<TaiChanCot>>(); var viTri = new Dictionary<LoaiCot, HashSet<string>>();
            foreach (var (ten, k, g, _) in Khung)
            {
                var sd = k.SoDo; var maCase = g.KetQua.Select(x => x.Ma).ToList();
                foreach (var nut in sd.Nut.Where(n => n.Goi != LoaiGoi.Khong))
                {
                    var pt = k.PhanTu.FirstOrDefault(p => p.Thanh.Count > 0 && sd.Thanh[p.Thanh[0]].NutDau == nut.So);
                    if (pt == null || LoaiCotCua(k, pt) is not LoaiCot lc || lc == LoaiCot.VanPhong) continue;
                    if (!tai.TryGetValue(lc, out var ds)) { tai[lc] = ds = new(); viTri[lc] = new(); }
                    viTri[lc].Add($"{ten}/{pt.Ma}");
                    // Cột hồi: lực cắt do gió lên tường hồi (ngoài mặt phẳng khung), hai đầu khớp nên V = qH/2, kể vào mọi tổ hợp
                    double vGio = 0;
                    if (lc == LoaiCot.Hoi && KqTai.Gio is { } gio)
                    {
                        var ys = k.PhanTu.Where(x => x.Loai is "Cot" or "CotHoi" && Math.Abs(x.Z0 - pt.Z0) < 1e-3).Select(x => x.Y0).OrderBy(y => y).ToList(); int i0 = ys.IndexOf(pt.Y0);
                        double bRong = ((i0 + 1 < ys.Count ? ys[i0 + 1] : pt.Y0) - (i0 > 0 ? ys[i0 - 1] : pt.Y0)) / 2;
                        vGio = gio.WDonVi * gio.GammaF * (Math.Abs(gio.CeD90) + Math.Max(Math.Abs(gio.CiAm), Math.Abs(gio.CiDuong))) * bRong * (pt.Z1 - pt.Z0) / 2;
                    }
                    foreach (var th in sd.ToHop.Where(t => t.TinhToan))
                    {
                        double ry = 0, rz = 0, rm = 0;
                        foreach (var kv in th.HeSo)
                        {
                            int c = maCase.IndexOf(kv.Key);
                            if (c < 0 || !g.KetQua[c].PhanLuc.TryGetValue(nut.So, out var r)) continue;
                            ry += kv.Value * r[0]; rz += kv.Value * r[1]; rm += kv.Value * r[2];
                        }
                        ds.Add(new TaiChanCot($"{ten}/{pt.Ma}/{th.Ma}", rz, -rm, Math.Sqrt(ry * ry + vGio * vGio)));
                    }
                }
            }
            double sau = kc.ZMatMong - kc.ZDayMong - 100;
            foreach (var lc in tai.Keys.OrderBy(x => x))
            {
                var td = lc switch { LoaiCot.Bien => kc.CotBienChan ?? kc.CotBien, LoaiCot.Giua => kc.CotGiua, _ => kc.CotHoi };
                bool ngam = lc != LoaiCot.Hoi && kc.ChanCot == LienKetGoi.Ngam;
                TinhChanCot Tinh(double choNeo) => new(td, ngam, _ct.CauTruc.Count > 0, Kq.BtMong, choNeo, tai[lc], ch);
                KetQuaChanCot? ThietKe(TinhChanCot t) => t.ThietKe(lc == LoaiCot.Hoi ? ch.ChanCot.DuongKinhNhoNhatCotHoi : ch.ChanCot.DuongKinhNhoNhat, ch.ChanCot.DayNhoNhat);
                var tinh = Tinh(sau); var kq = ThietKe(tinh);
                if (kq == null)
                {
                    double SauDay(double neo) => Math.Ceiling((neo + 100 - kc.ZMatMong) / 100 - 1e-9) * 100;
                    double? can = tinh.CacChieuSauLonHon().Where(n => SauDay(n) <= SauMongTuHaToiDa && ThietKe(Tinh(n)) != null).Select(n => (double?)SauDay(n)).FirstOrDefault();
                    if (can is double c && !(c < _sauMongCan)) _sauMongCan = c;
                    string cach = can is double c1 ? $"Cần đáy móng sâu ít nhất {Dd.S(c1 / 1000)} m để chôn bu lông neo, hoặc tăng cấp bê tông móng." : "Kỹ sư tăng cấp bê tông hoặc đổi giải pháp chân cột.";
                    Kq.CanhBao.Add($"Chân {TenLoaiCot(lc)} {td.Ten}: không có phương án bản đế, bu lông neo nào trong thư viện đạt với bê tông móng {Kq.BtMong.Cap} và đáy móng sâu {Dd.S(-kc.ZDayMong / 1000)} m; giữ theo cấu tạo, CHƯA ĐẠT. {cach}");
                    Kq.Bang.Add(new DongTongHop("Chân cột", $"Chân {TenLoaiCot(lc)}", string.Join(", ", viTri[lc].Select(x => x.Split('/')[1]).Distinct()), "theo cấu tạo", "–", 99, can is double c2 ? $"cần đáy móng sâu ít nhất {Dd.S(c2 / 1000)} m để chôn bu lông neo" : "không có bản đế, bu lông neo nào đủ", "KHÔNG ĐẠT"));
                    Kq.ChanCotKhongDat = true;
                    continue;
                }
                var tm = kq.Tm;
                tm.Ma = $"CC-{lc}"; tm.Ten = $"Chân {TenLoaiCot(lc)} {td.Ten}";
                tm.ViTri = $"{viTri[lc].Count} vị trí ({string.Join(", ", viTri[lc].Select(x => x.Split('/')[1]).Distinct())}) trên {viTri[lc].Select(x => x.Split('/')[0]).Distinct().Count()} khung";
                ChanCotTheoLoaiCot[lc] = kq;
                Kq.ChanCot.Add(tm);
                Kq.Bang.Add(new DongTongHop("Chân cột", tm.Ten, tm.ViTri, tm.TietDien, tm.CotThep, TinhChanCot.KhaiBao(lc, kq).HeSoSuDung ?? 0, tm.NoiLucChiPhoi, tm.KetLuan));
            }
        }

        public List<ChanCotKhaiBao> KhaiBaoChanCot() => ChanCotTheoLoaiCot.Select(kv => TinhChanCot.KhaiBao(kv.Key, kv.Value)).ToList();

        /// <summary>Thiết kế móng theo phản lực chân cột của mọi khung ngang (bao các tổ hợp), một loại móng cho mỗi loại cột.</summary>
        private void ThietKeMong()
        {
            var kc = M.KetCau;
            double zDay = kc.ZDayMong / 1000;
            double R = kc.SucChiuTai > 0 ? kc.SucChiuTai : _ch.Mong.SucChiuTaiMacDinh;
            var dc = _kb.DiaChat;
            double e0 = dc?.ModunBienDang ?? _ch.Mong.ModunBienDangMacDinh, gam = dc?.TrongLuongRieng ?? _ch.Mong.TrongLuongRiengDatMacDinh;
            var nen = kc.Nen; Kq.Nen = nen;
            bool eTheoLop = nen != null && dc?.ModunBienDang == null && nen.DuE0;
            if (eTheoLop) { e0 = nen!.E0Tai(-zDay) ?? e0; gam = dc?.TrongLuongRieng ?? nen.LopDayMong?.Gamma ?? gam; }
            string ccDat = eTheoLop ? "lớp đất dưới đáy móng, " + nen!.Nguon + "; tính lún theo từng lớp" : dc?.ModunBienDang != null ? "người dùng nhập (thietKeBtct.diaChat)" : "GIẢ ĐỊNH theo cấu hình – cần số liệu khảo sát";
            if (dc?.ModunBienDang == null && !eTheoLop && nen?.NenDungCoc != true) Kq.CanhBao.Add($"Móng: chưa nhập mô đun biến dạng nền (thietKeBtct.diaChat.modunBienDang); lún tính với E0 = {Dd.S(e0, "0")} kPa giả định.");
            var nhom = new Dictionary<LoaiCot, (DauVaoMong V, List<string> ViTri)>();
            if (!LaBtct) ThietKeChanCot();
            foreach (var (ten, k, g, _) in Khung)
            {
                var sd = k.SoDo;
                var maCase = g.KetQua.Select(x => x.Ma).ToList();
                foreach (var nut in sd.Nut.Where(n => n.Goi != LoaiGoi.Khong))
                {
                    var pt = k.PhanTu.FirstOrDefault(p => p.Thanh.Count > 0 && sd.Thanh[p.Thanh[0]].NutDau == nut.So);
                    if (pt == null) continue;
                    var lc = LoaiCotCua(k, pt);
                    if (lc == null) continue;
                    if (!nhom.TryGetValue(lc.Value, out var v))
                    {
                        var mong = kc.Mong.Where(m => m.LoaiCot == lc).Select(m => kc.TimLoaiMong(m.Ma)).FirstOrDefault(m => m != null);
                        double coL = mong != null && mong.CoBy > 0 ? mong.CoBy / 1000 : 0.6, coB = mong != null && mong.CoBx > 0 ? mong.CoBx / 1000 : 0.6;
                        if (ChanCotTheoLoaiCot.TryGetValue(lc.Value, out var chan))
                        {
                            // Cổ móng theo bản đế vừa tính; cột hồi đặt xoay nên h nằm theo phương X.
                            double Co(double canh) => Math.Ceiling((canh + 2 * _qkc.Mong.CoMongThemThep) / 50 - 1e-9) * 0.05;
                            bool xoay = lc == LoaiCot.Hoi; var pa = chan.PhuongAn;
                            coL = Co(xoay ? pa.B : pa.H); coB = Co(xoay ? pa.H : pa.B);
                        }
                        var dv = new DauVaoMong
                        {
                            Ma = "M-" + lc, CoL = coL, CoB = coB, D = -zDay, R = R, CanCuR = kc.CanCuSucChiuTai, E0 = e0, GammaDat = gam, CanCuDat = ccDat,
                            LunGioiHan = (LaBtct ? _ch.Mong.LunGioiHanBtct : _ch.Mong.LunGioiHanThep) / 1000, KhungThep = !LaBtct,
                            DungCoc = mong?.Loai == LoaiMongDinhVi.Coc, Nen = eTheoLop ? nen : null, NenCoc = nen,
                        };
                        if (mong?.Loai == LoaiMongDinhVi.Bang) { Kq.CanhBao.Add($"Móng {TenLoaiCot(lc.Value)}: mô hình chọn móng băng ({mong.Ma}) – phần mềm chưa thiết kế móng băng, giữ kích thước móng của mô hình."); nhom[lc.Value] = v = (dv, new List<string> { "BANG" }); }
                        else nhom[lc.Value] = v = (dv, new List<string>());
                    }
                    if (v.ViTri.Contains("BANG")) continue;
                    v.ViTri.Add($"{ten}/{pt.Ma}");
                    double dz = nut.Z - zDay;
                    var doc = LucDocTai(k, pt);
                    if (doc != null && doc.QMax > v.V.QDocMax) { v.V.QDocMax = doc.QMax; v.V.CanCuDoc = $"{ten}/{pt.Ma}: {doc.DienGiai}"; }
                    foreach (var th in sd.ToHop)
                    {
                        double ry = 0, rz = 0, rm = 0;
                        foreach (var kv in th.HeSo)
                        {
                            int c = maCase.IndexOf(kv.Key);
                            if (c < 0 || !g.KetQua[c].PhanLuc.TryGetValue(nut.So, out var r)) continue;
                            ry += kv.Value * r[0]; rz += kv.Value * r[1]; rm += kv.Value * r[2];
                        }
                        var t = new TaiMong($"{ten}/{pt.Ma}/{th.Ma}", rz, -rm + dz * ry, ry);
                        (th.TinhToan ? v.V.TinhToan : v.V.TieuChuan).Add(t);
                        if (doc != null)
                            (th.TinhToan ? v.V.DocTinhToan : v.V.DocTieuChuan).AddRange(ToHopDoc(t.Ma, th, doc, dz, ma => maCase.IndexOf(ma) is >= 0 and var c && g.KetQua[c].PhanLuc.TryGetValue(nut.So, out var r) ? r : null));
                    }
                }
            }
            int so = 0;
            foreach (var kvp in nhom.OrderBy(x => x.Key))
            {
                var lc = kvp.Key; var v = kvp.Value.V; var vt = kvp.Value.ViTri;
                if (vt.Contains("BANG") || v.TinhToan.Count == 0) continue;
                v.Ma = $"M{++so}";
                v.ViTri = $"{TenLoaiCot(lc)} – {vt.Count} vị trí ({string.Join(", ", vt.Select(x => x.Split('/')[1]).Distinct())}) trên {vt.Select(x => x.Split('/')[0]).Distinct().Count()} khung";
                KetQuaMong? kq = null;
                var coc = kc.CocDung;
                var cocCh = new CocCh { Tron = coc.Tron, Canh = coc.Canh, ChieuDai = coc.ChieuDai, SucChiuTai = coc.SucChiuTai, CapBeTong = _ch.Coc.CapBeTong, Thep = _ch.Coc.Thep, SoThanh = _ch.Coc.SoThanh, Phi = _ch.Coc.Phi, KhoangCachMin = _ch.Coc.KhoangCachMin, TamCocDenMepDai = _ch.Coc.TamCocDenMepDai, HeSoTangN = _ch.Coc.HeSoTangN, HDaiMin = _ch.Coc.HDaiMin, TyLeSucKhangNho = _ch.Coc.TyLeSucKhangNho, ChuyenViNgang = _ch.Coc.ChuyenViNgang, SucChiuNho = coc.SucChiuNho, GianCoc = _ct.KetCau?.GianCoc == true, Nguon = string.IsNullOrWhiteSpace(coc.CanCu) ? "người dùng nhập ketCau.coc.sucChiuTai" : coc.CanCu! };
                if (!v.DungCoc) kq = TinhMong.ThietKeMongDon(v, Kq.BtMong, Kq.ThMong, _ch);
                if (kq == null)
                {
                    if (!v.DungCoc) Kq.CanhBao.Add($"Móng {v.Ma} ({TenLoaiCot(lc)}): móng đơn vượt {Dd.S(_ch.Mong.CanhDonToiDa, "0")} mm hoặc không đạt – chuyển sang móng cọc.");
                    kq = TinhMong.ThietKeMongCoc(v, cocCh, Kq.BtMong, Kq.ThMong, _ch);
                }
                if (kq == null) { Kq.CanhBao.Add($"Móng {v.Ma} ({TenLoaiCot(lc)}): không tìm được phương án móng đơn hay móng cọc đạt."); continue; }
                kq.NMax = v.TinhToan.Max(t => t.N); kq.MMax = v.TinhToan.Max(t => Math.Abs(t.M));
                kq.Tm.Viet($"Ghi vào mô hình: ketCau.mong (loaiCot = {lc}) – bản vẽ kết cấu dùng kích thước và lưới thép này cho mọi móng {TenLoaiCot(lc)}.");
                Kq.Mong.Add(kq);
                MongTheoLoaiCot[lc] = kq;
                Kq.Bang.Add(new DongTongHop("Móng", $"{v.Ma} – {TenLoaiCot(lc)}", v.ViTri, kq.TenTietDien, kq.TenThep, kq.Tm.HeSoMax, kq.LaCoc ? $"Pmax = {Dd.S(kq.PCocMax, "0")} kN" : $"ptb = {Dd.S(kq.PTb, "0")}, pmax = {Dd.S(kq.PMax, "0")} kPa, S = {Dd.S(kq.Lun * 1000, "0.#")} mm", kq.Tm.KetLuan));
            }
        }

        /// <summary>Danh sách khai báo móng để ghi vào ketCau.mong của mô hình (khớp theo loại cột).</summary>
        public List<MongKhaiBao> KhaiBaoMong() => MongTheoLoaiCot.Select(kv => new MongKhaiBao
        {
            LoaiCot = kv.Key, Loai = kv.Value.LaCoc ? LoaiMong.Coc : LoaiMong.Don,
            Bx = Math.Round(kv.Value.B * 1000), By = Math.Round(kv.Value.L * 1000), H = Math.Round(kv.Value.H * 1000),
            CoBx = Math.Round(kv.Value.CoB * 1000), CoBy = Math.Round(kv.Value.CoL * 1000),
            ThepX = new ThepLuoiKhaiBao { Phi = kv.Value.PhiB, Buoc = kv.Value.SB },
            ThepY = new ThepLuoiKhaiBao { Phi = kv.Value.PhiL, Buoc = kv.Value.SL },
            SoCoc = kv.Value.LaCoc ? kv.Value.SoCoc : null,
            KhoangCachCoc = kv.Value.LaCoc && kv.Value.KhoangCachCoc > _ch.Coc.KhoangCachMin * M.KetCau.CocDung.Canh / 1000 + 1e-6 ? Math.Round(kv.Value.KhoangCachCoc * 1000) : null,
            NTinhToan = Math.Round(kv.Value.NMax, 1), MTinhToan = Math.Round(kv.Value.MMax, 1),
            ApLucTb = kv.Value.LaCoc ? null : Math.Round(kv.Value.PTb, 1), ApLucMax = kv.Value.LaCoc ? null : Math.Round(kv.Value.PMax, 1),
            PCocMax = kv.Value.LaCoc ? Math.Round(kv.Value.PCocMax, 1) : null, HeSoSuDung = Math.Round(kv.Value.Tm.HeSoMax, 3),
        }).ToList();
    }
}
