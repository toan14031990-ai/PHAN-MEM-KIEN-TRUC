using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Structural.NoiLuc;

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

        /// <summary>Thiết kế móng theo phản lực chân cột của mọi khung ngang (bao các tổ hợp), một loại móng cho mỗi loại cột.</summary>
        private void ThietKeMong()
        {
            var kc = M.KetCau;
            double zDay = kc.ZDayMong / 1000;
            double R = kc.SucChiuTai > 0 ? kc.SucChiuTai : _ch.Mong.SucChiuTaiMacDinh;
            var dc = _kb.DiaChat;
            double e0 = dc?.ModunBienDang ?? _ch.Mong.ModunBienDangMacDinh, gam = dc?.TrongLuongRieng ?? _ch.Mong.TrongLuongRiengDatMacDinh;
            string ccDat = dc?.ModunBienDang != null ? "người dùng nhập (thietKeBtct.diaChat)" : "GIẢ ĐỊNH theo cấu hình – cần số liệu khảo sát";
            if (dc?.ModunBienDang == null) Kq.CanhBao.Add($"Móng: chưa nhập mô đun biến dạng nền (thietKeBtct.diaChat.modunBienDang); lún tính với E0 = {Dd.S(e0, "0")} kPa giả định.");
            var nhom = new Dictionary<LoaiCot, (DauVaoMong V, List<string> ViTri)>();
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
                        var dv = new DauVaoMong
                        {
                            Ma = "M-" + lc, CoL = coL, CoB = coB, D = -zDay, R = R, CanCuR = kc.CanCuSucChiuTai, E0 = e0, GammaDat = gam, CanCuDat = ccDat,
                            LunGioiHan = (LaBtct ? _ch.Mong.LunGioiHanBtct : _ch.Mong.LunGioiHanThep) / 1000, KhungThep = !LaBtct,
                            DungCoc = mong?.Loai == LoaiMongDinhVi.Coc,
                        };
                        if (mong?.Loai == LoaiMongDinhVi.Bang) { Kq.CanhBao.Add($"Móng {TenLoaiCot(lc.Value)}: mô hình chọn móng băng ({mong.Ma}) – mốc 7 chưa thiết kế móng băng, giữ móng sơ bộ."); nhom[lc.Value] = v = (dv, new List<string> { "BANG" }); }
                        else nhom[lc.Value] = v = (dv, new List<string>());
                    }
                    if (v.ViTri.Contains("BANG")) continue;
                    v.ViTri.Add($"{ten}/{pt.Ma}");
                    double dz = nut.Z - zDay;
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
                var coc = _ct.KetCau?.Coc;
                var cocCh = new CocCh { Canh = coc?.Canh ?? _ch.Coc.Canh, ChieuDai = coc?.ChieuDai ?? _ch.Coc.ChieuDai, SucChiuTai = coc?.SucChiuTai ?? _ch.Coc.SucChiuTai, CapBeTong = _ch.Coc.CapBeTong, Thep = _ch.Coc.Thep, SoThanh = _ch.Coc.SoThanh, Phi = _ch.Coc.Phi, KhoangCachMin = _ch.Coc.KhoangCachMin, TamCocDenMepDai = _ch.Coc.TamCocDenMepDai, HeSoTangN = _ch.Coc.HeSoTangN, HDaiMin = _ch.Coc.HDaiMin, TyLeSucKhangNho = _ch.Coc.TyLeSucKhangNho, Nguon = coc != null ? "người dùng nhập ketCau.coc.sucChiuTai" : _ch.Coc.Nguon };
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
            NTinhToan = Math.Round(kv.Value.NMax, 1), MTinhToan = Math.Round(kv.Value.MMax, 1),
            ApLucTb = kv.Value.LaCoc ? null : Math.Round(kv.Value.PTb, 1), ApLucMax = kv.Value.LaCoc ? null : Math.Round(kv.Value.PMax, 1),
            PCocMax = kv.Value.LaCoc ? Math.Round(kv.Value.PCocMax, 1) : null, HeSoSuDung = Math.Round(kv.Value.Tm.HeSoMax, 3),
        }).ToList();
    }
}
