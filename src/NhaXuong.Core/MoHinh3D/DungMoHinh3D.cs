using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.MoHinh3D
{
    /// <summary>Dựng <see cref="MoHinh3D"/> từ mô hình đã dựng: lưới trục, cao độ, cột, kèo, dầm, xà gồ, giằng (mô hình kết cấu),
    /// tường, cửa, nền, sàn, mái (mô hình kiến trúc), móng, cọc, giằng móng. Không tính lại gì: mọi toạ độ, tiết diện lấy từ
    /// <see cref="MoHinhDaDung"/> nên khớp bản vẽ, thuyết minh và thống kê.</summary>
    public static class DungMoHinh3D
    {
        public const string Mong = "MONG", Tang1 = "T1", Vai = "VAI", Mai = "MAI";
        /// <summary>Lưới trục vươn ra ngoài trục biên (mm).</summary>
        public const double VuonTruc = 3000;

        private static string S(double v, string f = "0.###") => v.ToString(f, CultureInfo.InvariantCulture);
        private static string CaoDoChu(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);

        public static MoHinh3D Dung(MoHinhDaDung m)
        {
            var ct = m.CongTrinh;
            var kc = m.KetCau;
            var kt = m.KienTruc;
            var mai = kt.Mai;
            var q = m.QuyTacKetCau;
            var kq = new MoHinh3D
            {
                TenCongTrinh = string.IsNullOrWhiteSpace(ct.ThongTin.Ten) ? ct.ChuTheoNha("NHÀ XƯỞNG") : ct.ThongTin.Ten, LaNhaVanPhong = ct.LaNhaVanPhong,
                HangMuc = ct.ThongTin.HangMuc, DiaDiem = ct.ThongTin.DiaDiem?.Ten ?? "", ChuDauTu = ct.ThongTin.ChuDauTu,
                MaHoSo = ct.ThongTin.MaHoSo, CotNen = ct.ThongTin.CotNen,
                VatLieuKhung = kc.VatLieuKhung, TietDienDaTinh = kc.TietDienDaTinh, NguonTietDien = kc.GhiChuNguonTietDien,
            };
            string thep = "Thép " + q.Thep.MacThep, beTong = "Bê tông " + q.Thep.CapBeTong;
            string VL(TietDienKc t) => t.VatLieu == VatLieuKc.Thep ? thep : beTong;
            var dungMa = new HashSet<string>();
            T Them<T>(T p) where T : PhanTu3D
            {
                string goc = p.Ma; int i = 1;
                while (!dungMa.Add(p.Ma)) p.Ma = $"{goc}#{++i}";
                kq.PhanTu.Add(p);
                return p;
            }

            // ─────────── lưới trục ───────────
            var l = m.LuoiTruc;
            double xMin = l.TrucNgang.Min(t => t.ToaDo) - VuonTruc, xMax = l.TrucNgang.Max(t => t.ToaDo) + VuonTruc;
            double yMin = l.TrucDoc.Min(t => t.ToaDo) - VuonTruc, yMax = l.TrucDoc.Max(t => t.ToaDo) + VuonTruc;
            foreach (var t in l.TrucNgang) kq.Truc.Add(new Truc3D { Ten = t.Ten, Ngang = true, ToaDo = t.ToaDo, Tu = yMin, Den = yMax, LaTrucPhu = t.LaTrucPhu });
            foreach (var t in l.TrucDoc) kq.Truc.Add(new Truc3D { Ten = t.Ten, Ngang = false, ToaDo = t.ToaDo, Tu = xMin, Den = xMax, LaTrucPhu = t.LaTrucPhu });

            // ─────────── cao độ ───────────
            var vp = ct.KhoiVanPhong;
            var ntx = kt.NhieuTang;
            double ZSanTang(int tang)
            {
                if (ntx != null) return tang <= 1 ? 0 : tang > ntx.SoTang ? mai.CaoDoDinhCot : ntx.ZTang(tang);
                if (vp == null || tang <= 1) return tang <= 1 && vp != null ? vp.CotNenTang1 : 0;
                double z = vp.CotNenTang1;
                for (int k = 1; k < tang; k++) z += vp.CaoTang(k);
                return z;
            }
            string MaTang(int tang) => tang <= 1 ? Tang1 : "T" + tang;
            kq.CaoDo.Add(new CaoDo3D { Ma = Mong, Ten = $"MÓNG (ĐÁY {CaoDoChu(kc.ZDayMong)})", Z = kc.ZDayMong });
            kq.CaoDo.Add(new CaoDo3D { Ma = Tang1, Ten = "TẦNG 1 – NỀN ±0.000", Z = 0 });
            foreach (var (tang, z) in kc.SanVanPhong)
                kq.CaoDo.Add(new CaoDo3D { Ma = MaTang(tang), Ten = $"TẦNG {tang} VĂN PHÒNG {CaoDoChu(z)}", Z = z });
            if (ntx != null)
                foreach (var sn in ntx.San) kq.CaoDo.Add(new CaoDo3D { Ma = MaTang(sn.Tang), Ten = $"TẦNG {sn.Tang} – SÀN {CaoDoChu(sn.Z)}", Z = sn.Z });
            double? zVai = kc.DamCauTrucDs.Count > 0 ? kc.DamCauTrucDs.Min(d => d.ZTren - d.TietDien.H) : null;
            if (zVai is double zv) kq.CaoDo.Add(new CaoDo3D { Ma = Vai, Ten = $"VAI CỘT {CaoDoChu(zv)}", Z = zv });
            kq.CaoDo.Add(new CaoDo3D { Ma = Mai, Ten = $"ĐỈNH CỘT {CaoDoChu(mai.CaoDoDinhCot)}", Z = mai.CaoDoDinhCot });
            kq.CaoDo.Sort((a, b) => a.Z.CompareTo(b.Z));

            // ─────────── cột ───────────
            var cotTheoDinhVi = new Dictionary<CotDinhVi, Thanh3D>();
            foreach (var c in kc.Cot)
            {
                var cv = c.Cot;
                var nhom = cv.Loai switch { LoaiCot.Hoi => NhomPhanTu.CotHoi, LoaiCot.VanPhong => NhomPhanTu.CotVanPhong, _ => NhomPhanTu.Cot };
                string loai = cv.Loai switch { LoaiCot.Bien => "biên", LoaiCot.Giua => "giữa", LoaiCot.Hoi => "hồi", _ => "văn phòng" };
                var t = Them(new Thanh3D
                {
                    Ma = $"COT/{cv.ViTri}{(cv.TaiKheNhiet ? (cv.X < l.Tim(cv.TrucNgang)!.ToaDo ? "a" : "b") : "")}", KyHieu = c.Ma,
                    Ten = $"Cột {loai} {c.Ma} {cv.ViTri}", Nhom = nhom, Tang = Tang1, ViTri = cv.ViTri,
                    Dau = new Diem3(cv.X, c.YChan, c.ZChan), Cuoi = new Diem3(cv.X, cv.Y, c.TietDienChan == null ? c.ZDinh : c.ChiVatTangTren ? c.ZBatDauVat : c.ZHetVat),
                    TdDau = c.TdChan, TdCuoi = c.TietDien, VatLieu = VL(c.TietDien),
                    // Cột khung: h theo Y (uốn trong mặt phẳng khung); cột hồi đặt xoay: h theo X (chịu gió lên tường hồi).
                    HuongCao = cv.Loai == LoaiCot.Hoi ? Diem3.TrucX : Diem3.TrucY,
                    BenNgoai = cv.Loai != LoaiCot.VanPhong && cv.Loai != LoaiCot.Giua,
                });
                t.ThuocTinh["LienKetChan"] = c.Chan == LienKetGoi.Ngam ? "ngàm" : "khớp";
                cotTheoDinhVi[cv] = t;
                // Nhà nhiều tầng: đoạn vát chỉ ở tầng trên cùng, đặt trên đoạn cột không đổi tiết diện.
                if (c.ChiVatTangTren)
                    t = Them(new Thanh3D
                    {
                        Ma = t.Ma + "/VAT", KyHieu = c.Ma, Ten = t.Ten + " (đoạn vát tầng trên cùng)", Nhom = nhom, Tang = Tang1, ViTri = cv.ViTri, VatLieu = t.VatLieu,
                        Dau = new Diem3(cv.X, c.YTai(c.ZBatDauVat), c.ZBatDauVat), Cuoi = new Diem3(cv.X, cv.Y, c.ZHetVat), TdDau = c.TietDienChan!, TdCuoi = c.TietDien, HuongCao = Diem3.TrucY, BenNgoai = t.BenNgoai,
                    });
                // Cột vát: đoạn đầu cột không đổi tiết diện, cao hết vùng liên kết kèo.
                if (c.TietDienChan != null)
                    Them(new Thanh3D
                    {
                        Ma = cotTheoDinhVi[cv].Ma + "/DAU", KyHieu = c.Ma, Ten = cotTheoDinhVi[cv].Ten + " (đoạn đầu)", Nhom = nhom, Tang = Tang1, ViTri = cv.ViTri, VatLieu = t.VatLieu,
                        Dau = t.Cuoi, Cuoi = new Diem3(cv.X, cv.Y, c.ZDinh), TdDau = c.TietDien, TdCuoi = c.TietDien, HuongCao = Diem3.TrucY, BenNgoai = t.BenNgoai,
                    });
            }

            // ─────────── kèo / dầm mái (khung ngang) ───────────
            var keo = kc.Keo;
            foreach (var k in kc.KhungNgang)
            {
                var cotNut = k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot).GroupBy(t => t.NutCuoi).ToDictionary(g => g.Key, g => g.First());
                var dinhCot = new HashSet<int>(k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot).Select(t => t.NutCuoi)
                    .Where(n => !k.Thanh.Any(t => t.Loai == LoaiThanhKhung.Cot && t.NutDau == n)));
                foreach (var t in k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Keo))
                {
                    var a = k.TimNut(t.NutDau); var b = k.TimNut(t.NutCuoi);
                    var pa = new Diem3(k.X, a.Y, a.Z); var pb = new Diem3(k.X, b.Y, b.Z);
                    var d = (pb - pa).DonVi;
                    // Cắt kèo tại mặt cột (đầu kèo gối lên đỉnh cột): dời theo trục kèo sao cho hình chiếu bằng = h/2 cột.
                    double CatTai(int nut) => dinhCot.Contains(nut) && cotNut.TryGetValue(nut, out var tc) ? tc.TietDienCuoi.H / 2 : 0;
                    double ca = CatTai(t.NutDau), cb = CatTai(t.NutCuoi);
                    if (Math.Abs(d.Y) > 1e-9) { pa = pa + d * (ca / Math.Abs(d.Y)); pb = pb - d * (cb / Math.Abs(d.Y)); }
                    var len = (pb - pa).DonVi;
                    var tk = Them(new Thanh3D
                    {
                        Ma = $"KEO/{k.Ten}/{t.Ma}", KyHieu = t.Ma, Ten = $"{(k.VatLieu == VatLieuKc.Thep ? "Kèo" : "Dầm mái")} {t.Ma} ({k.Ten})",
                        Nhom = NhomPhanTu.Keo, Tang = Mai, ViTri = $"trục {k.Truc}, {t.ViTri}",
                        Dau = pa, Cuoi = pb, TdDau = t.TietDienDau, TdCuoi = t.TietDienCuoi, VatLieu = VL(t.TietDienDau),
                        HuongCao = LenVuongGoc(len),
                        // Đường nút là tim kèo (mặt trên kèo hạ h/2): tiết diện nách sâu hơn dời xuống để mặt trên phẳng.
                        LechDau = Math.Max(0, (t.TietDienDau.H - keo.H) / 2), LechCuoi = Math.Max(0, (t.TietDienCuoi.H - keo.H) / 2),
                    });
                    if (t.KhopDau || t.KhopCuoi) tk.ThuocTinh["LienKet"] = "khớp với cột";
                }
            }

            // ─────────── dầm cầu trục, dầm văn phòng, giằng móng ───────────
            void Dam(DamKc dk, NhomPhanTu nhom, string tang, string ten, string ma)
            {
                double zc = dk.ZTren - dk.TietDien.H / 2;
                var t = Them(new Thanh3D
                {
                    Ma = ma, KyHieu = dk.Ma, Ten = ten, Nhom = nhom, Tang = tang, ViTri = $"({S(dk.X0, "0")}, {S(dk.Y0, "0")}) – ({S(dk.X1, "0")}, {S(dk.Y1, "0")})",
                    Dau = new Diem3(dk.X0, dk.Y0, zc), Cuoi = new Diem3(dk.X1, dk.Y1, zc), TdDau = dk.TietDien, TdCuoi = dk.TietDien,
                    VatLieu = VL(dk.TietDien), HuongCao = Diem3.TrucZ,
                });
                t.ThuocTinh["CaoDoMatTren"] = CaoDoChu(dk.ZTren);
            }
            foreach (var d in kc.DamCauTrucDs) Dam(d, NhomPhanTu.DamCauTruc, zVai.HasValue ? Vai : Tang1, $"Dầm cầu trục {d.Ma}", $"DCT/{d.Ma}");
            foreach (var r in kc.ChanCuoiRayDs)
            {
                double zc = r.ZTren + r.TietDien.H / 2;
                var t = Them(new Thanh3D
                {
                    Ma = $"CCR/{r.Ma}", KyHieu = r.Ma, Ten = $"Chặn cuối ray {r.Ma} ({r.TietDien.Ten}, dài {S(r.Dai, "0")})", Nhom = NhomPhanTu.ChanCuoiRay,
                    Tang = zVai.HasValue ? Vai : Tang1, ViTri = $"X = {S(r.X, "0")}, Y = {S(r.Y, "0")}",
                    Dau = new Diem3(Math.Min(r.X, r.XNgoai), r.Y, zc), Cuoi = new Diem3(Math.Max(r.X, r.XNgoai), r.Y, zc),
                    TdDau = r.TietDien, TdCuoi = r.TietDien, VatLieu = VL(r.TietDien), HuongCao = Diem3.TrucZ,
                });
                t.ThuocTinh["MatChan"] = $"X = {S(r.X, "0")} (mặt tì giảm chấn)";
                if (r.DungTruocVanPhong) t.ThuocTinh["DungTruocVanPhong"] = "có (đầu đường chạy dừng trước khối văn phòng)";
            }
            foreach (var d in kc.DamVanPhong) Dam(d, NhomPhanTu.DamVanPhong, MaTang(d.Tang), $"Dầm sàn văn phòng {d.Ma}", $"DVP/{d.Ma}");
            foreach (var d in kc.DamSanChinh) Dam(d, NhomPhanTu.DamSanXuong, MaTang(d.Tang), $"Dầm sàn chính {d.Ma}", $"DSC/{d.Ma}");
            foreach (var d in kc.DamSanPhu) Dam(d, NhomPhanTu.DamSanXuong, MaTang(d.Tang), $"Dầm sàn phụ {d.Ma}", $"DSP/{d.Ma}");
            int ig = 0;
            foreach (var d in kc.GiangMong) Dam(d, NhomPhanTu.GiangMong, Mong, $"Giằng móng {d.Ma}-{++ig}", $"DGM/{ig}");

            // ─────────── xà gồ mái (nằm trên mặt kèo, bụng vuông góc mặt mái) ───────────
            int ix = 0;
            foreach (var h in kc.XaGoMaiDs)
            {
                var mm = mai.Mat[h.Mat];
                double doc = (mm.Zt1 - mm.Zt0) / (mm.Y1 - mm.Y0);
                var n = new Diem3(0, -doc, 1).DonVi; // pháp tuyến mặt mái (hướng lên)
                var td = kc.XaGoMai;
                var p0 = new Diem3(h.X0, h.Y, h.Z) + n * (td.H / 2);
                Them(new Thanh3D
                {
                    Ma = $"XGM/{h.Mat}/{++ix}", KyHieu = "XG", Ten = $"Xà gồ mái {td.Ten} (mặt {h.Mat + 1}, Y = {S(h.Y, "0")})", Nhom = NhomPhanTu.XaGoMai, Tang = Mai,
                    Dau = p0, Cuoi = p0 + new Diem3(h.X1 - h.X0, 0, 0), TdDau = td, TdCuoi = td, VatLieu = thep, HuongCao = n, ViTri = $"Y = {S(h.Y, "0")}",
                });
            }

            // ─────────── xà gồ tường (bụng nằm ngang, ra ngoài mép cột) ───────────
            var docTruc = l.TrucDocChinh.ToList(); var ngangTruc = l.TrucNgangChinh.ToList();
            int it = 0;
            foreach (var h in kc.XaGoTuongDs)
            {
                var td = kc.XaGoTuong;
                var tr = l.Tim(h.Mat);
                if (tr == null) continue;
                Diem3 ra, p0, p1;
                if (h.DocNha)
                {
                    ra = tr.ToaDo <= docTruc[0].ToaDo + 1 ? -Diem3.TrucY : Diem3.TrucY;
                    p0 = new Diem3(h.S0, tr.ToaDo, h.Z); p1 = new Diem3(h.S1, tr.ToaDo, h.Z);
                }
                else
                {
                    ra = tr.ToaDo <= ngangTruc[0].ToaDo + 1 ? -Diem3.TrucX : Diem3.TrucX;
                    p0 = new Diem3(tr.ToaDo, h.S0, h.Z); p1 = new Diem3(tr.ToaDo, h.S1, h.Z);
                }
                var lech = ra * (td.H / 2);
                Them(new Thanh3D
                {
                    Ma = $"XGT/{h.Mat}/{++it}", KyHieu = "XGT", Ten = $"Xà gồ tường {td.Ten} trục {h.Mat} {CaoDoChu(h.Z)}", Nhom = NhomPhanTu.XaGoTuong, Tang = Tang1,
                    Dau = p0 + lech, Cuoi = p1 + lech, TdDau = td, TdCuoi = td, VatLieu = thep, HuongCao = ra, ViTri = $"trục {h.Mat}", BenNgoai = true,
                });
            }

            // ─────────── giằng, thanh chống ───────────
            void Thanh(ThanhKhongGian g, NhomPhanTu nhom, string tang, string ten, string ma)
            {
                var a = new Diem3(g.X0, g.Y0, g.Z0); var b = new Diem3(g.X1, g.Y1, g.Z1);
                Them(new Thanh3D
                {
                    Ma = ma, KyHieu = g.Ma, Ten = ten, Nhom = nhom, Tang = tang, Dau = a, Cuoi = b, TdDau = g.TietDien, TdCuoi = g.TietDien,
                    VatLieu = thep, HuongCao = LenVuongGoc((b - a).DonVi), ViTri = g.Mat,
                });
            }
            if (kc.ChanMai is { } cmk)
            {
                int iTru = 0, iXg = 0;
                foreach (var t in cmk.TruDs)
                    Them(new Thanh3D
                    {
                        Ma = $"CHANMAI/TRU{++iTru}", KyHieu = "TCM", Ten = $"Trụ tường chắn mái {t.TietDien.Ten}", Nhom = NhomPhanTu.ThanhChong, Tang = Mai, ViTri = $"X = {S(t.X0, "0")}, Y = {S(t.Y0, "0")}",
                        Dau = new Diem3(t.X0, t.Y0, t.Z0), Cuoi = new Diem3(t.X1, t.Y1, t.Z1), TdDau = t.TietDien, TdCuoi = t.TietDien, VatLieu = thep, HuongCao = ChanMaiKc.TruHoi(t) ? Diem3.TrucX : Diem3.TrucY,
                    });
                foreach (var x in cmk.XaGoDs)
                {
                    bool hoi = x.Mat == "HOI";
                    Them(new Thanh3D
                    {
                        Ma = $"CHANMAI/XG{++iXg}", KyHieu = "XGCM", Ten = $"Xà gồ tường chắn mái {x.TietDien.Ten}", Nhom = NhomPhanTu.XaGoTuong, Tang = Mai, ViTri = $"Cao độ {CaoDoChu(x.Z0)}",
                        Dau = new Diem3(x.X0, x.Y0, x.Z0), Cuoi = new Diem3(x.X1, x.Y1, x.Z1), TdDau = x.TietDien, TdCuoi = x.TietDien, VatLieu = thep, HuongCao = hoi ? Diem3.TrucX : Diem3.TrucY,
                    });
                }
            }
            int n1 = 0, n2 = 0, n3 = 0, n4 = 0;
            foreach (var g in kc.ThanhChongXaGoDs) Thanh(g, NhomPhanTu.ThanhChongXaGo, Mai, $"Thanh chống xà gồ {g.TietDien.Ten}", $"TCXG/{++n1}");
            foreach (var g in kc.GiangMaiDs) Thanh(g, NhomPhanTu.GiangMai, Mai, $"Giằng mái {g.TietDien.Ten}", $"GMAI/{++n2}");
            foreach (var g in kc.GiangCotDs) Thanh(g, NhomPhanTu.GiangCot, Tang1, $"Giằng cột {g.TietDien.Ten} trục {g.Mat}", $"GCOT/{++n3}");
            foreach (var g in kc.ThanhChongDs) Thanh(g, NhomPhanTu.ThanhChong, g.Ma == MoHinhKetCau.MaChongCot ? Tang1 : Mai, $"{(g.Ma == "CN" ? "Thanh chống nóc" : g.Ma == MoHinhKetCau.MaChongCot ? "Thanh chống giữa cột" : "Thanh chống đỉnh cột")} {g.TietDien.Ten}", $"TC/{++n4}");

            // ─────────── mái ───────────
            double dayMai = DayMai(mai);
            for (int i = 0; i < mai.Mat.Count; i++)
            {
                var mm = mai.Mat[i];
                var (tonA, tonB) = mai.DoanTon(mm);
                var p = Them(new MatMai3D
                {
                    Ma = $"MAI/{i + 1}", KyHieu = "MÁI", Ten = $"Mặt mái {i + 1} ({mai.LoaiTon} {S(mai.DayTon, "0.##")} mm, dốc {S(mai.DoDoc, "0.#")}%)", Nhom = NhomPhanTu.MaiTon, Tang = Mai,
                    X0 = mai.XMin, X1 = mai.XMax, Y0 = tonA, Y1 = tonB, Z0 = mm.Zt(tonA) + mai.DayMaiDung, Z1 = mm.Zt(tonB) + mai.DayMaiDung, Day = dayMai,
                    VatLieu = $"Tôn {mai.LoaiTon} {S(mai.DayTon, "0.##")} mm", ChiuLuc = false, BenNgoai = true,
                });
                if (mai.LopMai.Count > 0) p.ThuocTinh["CacLop"] = string.Join("; ", mai.LopMai);
                foreach (var c in kc.NocGio.Select(n => n.ViTri))
                {
                    double a = Math.Max(tonA, c.YTim - c.Rong / 2), b = Math.Min(tonB, c.YTim + c.Rong / 2);
                    if (b - a > 1) p.Hong.Add((Math.Max(mai.XMin, c.X0), Math.Min(mai.XMax, c.X1), a, b));
                }
            }

            // ─────────── nóc gió: khung thép hình, xà gồ, giằng dọc, tôn ───────────
            int ing = 0;
            foreach (var ng in kc.NocGio)
            {
                ing++;
                var c = ng.ViTri;
                int ik = 0;
                foreach (double x in ng.X)
                {
                    ik++;
                    foreach (var t in ng.Thanh.Where(t => t.Phan is PhanNocGio.Tru or PhanNocGio.KeoNoc or PhanNocGio.DiemTreo))
                    {
                        string ten = t.Phan switch { PhanNocGio.Tru => "Trụ nóc gió", PhanNocGio.KeoNoc => "Kèo nóc của nóc gió", _ => "Đoạn treo nóc gió" };
                        Them(new Thanh3D
                        {
                            Ma = $"NOCGIO/{ing}/K{ik}/{t.Phan switch { PhanNocGio.Tru => "TRU", PhanNocGio.KeoNoc => "KEO", _ => "TREO" }}{(t.Ben < 0 ? "a" : "b")}", KyHieu = "NG", Ten = $"{ten} {ng.Khung.Ten}",
                            Nhom = NhomPhanTu.KhungNocGio, Tang = Mai, ViTri = $"X = {S(x, "0")}", Dau = new Diem3(x, t.Dau.Y, t.Dau.Z), Cuoi = new Diem3(x, t.Cuoi.Y, t.Cuoi.Z),
                            TdDau = ng.Khung, TdCuoi = ng.Khung, VatLieu = thep, HuongCao = new Diem3(0, t.HuongCao.Y, t.HuongCao.Z),
                        });
                    }
                }
                for (int d = 0; d < ng.DamPhu.Count; d++)
                {
                    var g = ng.DamPhu[d]; var tru = ng.Thanh.Where(t => t.Phan == PhanNocGio.Tru).OrderBy(t => t.Ben).ElementAt(d % 2);
                    // Bụng dầm theo phương trụ (vuông góc mái)
                    Them(new Thanh3D
                    {
                        Ma = $"NOCGIO/{ing}/DAMPHU{d + 1}", KyHieu = "DPN", Ten = $"Dầm phụ đỡ khung đầu nóc gió {g.TietDien.Ten}", Nhom = NhomPhanTu.Keo, Tang = Mai, ViTri = $"Y = {S(g.Y0, "0")}",
                        Dau = new Diem3(g.X0, g.Y0, g.Z0), Cuoi = new Diem3(g.X1, g.Y1, g.Z1), TdDau = g.TietDien, TdCuoi = g.TietDien, VatLieu = thep,
                        HuongCao = new Diem3(0, tru.Cuoi.Y - tru.Dau.Y, tru.Cuoi.Z - tru.Dau.Z).DonVi,
                    });
                }
                int igg = 0;
                foreach (var g in ng.Giang) Thanh(g, NhomPhanTu.GiangMai, Mai, $"Giằng dọc nóc gió {g.TietDien.Ten}", $"NOCGIO/{ing}/GIANG{++igg}");
                int ixg = 0;
                foreach (var t in ng.Thanh.Where(t => t.Phan is PhanNocGio.XaGoDo or PhanNocGio.XaGoMai))
                {
                    bool doTon = t.Phan == PhanNocGio.XaGoDo;
                    var td = doTon ? ng.XaGoDo : ng.XaGoMai;
                    var a = new Diem3(c.X0, t.Dau.Y, t.Dau.Z); var b = new Diem3(c.X1, t.Dau.Y, t.Dau.Z);
                    // Bụng xà gồ C nằm trên: trục x của tiết diện (HuongCao × hướng thanh) phải chỉ xuống, nên hai bên chạy ngược chiều nhau.
                    if (doTon && t.Ben < 0) (a, b) = (b, a);
                    Them(new Thanh3D
                    {
                        Ma = $"NOCGIO/{ing}/XG{++ixg}", KyHieu = "XGNG", Ten = $"Xà gồ {(doTon ? "đỡ tôn" : "mái")} nóc gió {td.Ten}", Nhom = NhomPhanTu.XaGoNocGio, Tang = Mai,
                        ViTri = $"Y = {S(t.Dau.Y, "0")}", Dau = a, Cuoi = b, TdDau = td, TdCuoi = td, VatLieu = thep, HuongCao = new Diem3(0, t.HuongCao.Y, t.HuongCao.Z),
                    });
                }
                string vlTon = $"Tôn {mai.LoaiTon} {S(mai.DayTon, "0.##")} mm";
                double doc = mai.DoDoc / 100, dMep = c.Rong / 2 + c.Vuon, dayTon = Math.Max(0.45, mai.DayTon);
                foreach (int ben in new[] { -1, 1 })
                    Them(new MatMai3D
                    {
                        Ma = $"NOCGIO/{ing}/MAI{(ben < 0 ? "a" : "b")}", KyHieu = "MÁI NG", Ten = "Mái nóc gió", Nhom = NhomPhanTu.TonNocGio, Tang = Mai, X0 = c.X0, X1 = c.X1,
                        Y0 = ben < 0 ? c.YTim - dMep : c.YTim, Y1 = ben < 0 ? c.YTim : c.YTim + dMep, Z0 = ben < 0 ? c.ZDinh - doc * dMep : c.ZDinh, Z1 = ben < 0 ? c.ZDinh : c.ZDinh - doc * dMep,
                        Day = dayMai, VatLieu = vlTon, ChiuLuc = false, BenNgoai = true,
                    });
                void Vach(string ma, string ten, Diem2 dau, Diem2 cuoi, Diem2 trong, double zChan, List<(double, double)> dinh) => Them(new Tuong3D
                {
                    Ma = $"NOCGIO/{ing}/{ma}", MaGoc = $"NOCGIO/{ing}/{ma}", KyHieu = "TÔN NG", Ten = ten, Nhom = NhomPhanTu.TonNocGio, Tang = Mai, Dau = dau, Cuoi = cuoi, Day = dayTon,
                    ZChan = zChan, Dinh = dinh, PhapTuyenTrong = trong, LoaiTuong = LoaiTuong.BaoChe, VatLieu = vlTon, ChiuLuc = false, BenNgoai = true,
                });
                var hinh = HinhNocGio.Dung(c, mai);
                foreach (var g in hinh.Where(g => g.Phan is PhanNocGio.TonDiem or PhanNocGio.TonChan))
                {
                    // Mặt trong tôn tựa đầu xà gồ đỡ.
                    double y = c.YTim + g.Ben * (g.Bien.Min(p => Math.Abs(p.Y - c.YTim)) + dayTon / 2), z0 = g.Bien.Min(p => p.Z), z1 = g.Bien.Max(p => p.Z);
                    Vach($"{(g.Phan == PhanNocGio.TonDiem ? "DIEM" : "CHAN")}{(g.Ben < 0 ? "a" : "b")}", g.Phan == PhanNocGio.TonDiem ? "Tôn diềm nóc gió" : "Tôn chân nóc gió",
                        new Diem2(c.X0, y), new Diem2(c.X1, y), new Diem2(0, -g.Ben), z0, new() { (0, z1), (c.X1 - c.X0, z1) });
                }
                // Tôn bịt đầu: ba mảnh mỗi đầu, chân phẳng nên mảnh giữa cắm qua mái chính vài cm ở quanh nóc.
                double rc = hinh.Where(g => g.Phan == PhanNocGio.TonChan).Max(g => g.Bien.Max(p => p.Y - c.YTim)), rd = hinh.Where(g => g.Phan == PhanNocGio.TonDiem).Max(g => g.Bien.Max(p => p.Y - c.YTim));
                double zd = hinh.Where(g => g.Phan == PhanNocGio.TonDiem).Min(g => g.Bien.Min(p => p.Z)), zDuoiTon = c.ZDinh - dayMai;
                foreach (var (x, ra, dau) in new[] { (c.X0, -1, "D"), (c.X1, 1, "C") })
                {
                    double xt = x + ra * dayTon / 2;
                    var trong = new Diem2(-ra, 0);
                    Vach($"BIT{dau}1", "Tôn bịt đầu nóc gió", new Diem2(xt, c.YTim - rc), new Diem2(xt, c.YTim + rc), trong, mai.Zs(c.YTim - rc),
                        new() { (0, zDuoiTon - doc * rc), (rc, zDuoiTon), (2 * rc, zDuoiTon - doc * rc) });
                    Vach($"BIT{dau}2", "Tôn bịt đầu nóc gió", new Diem2(xt, c.YTim - rd), new Diem2(xt, c.YTim - rc), trong, zd, new() { (0, zDuoiTon - doc * rd), (rd - rc, zDuoiTon - doc * rc) });
                    Vach($"BIT{dau}3", "Tôn bịt đầu nóc gió", new Diem2(xt, c.YTim + rc), new Diem2(xt, c.YTim + rd), trong, zd, new() { (0, zDuoiTon - doc * rc), (rd - rc, zDuoiTon - doc * rd) });
                }
            }

            // ─────────── nền, sàn văn phòng ───────────
            var nen = kt.Nen;
            if (nen.XMax > nen.XMin)
            {
                var s = Them(new San3D
                {
                    Ma = "NEN", KyHieu = "NỀN", Ten = $"{ct.ChuTheoNha("Nền xưởng")} dày {S(mai.DayNen, "0")}", Nhom = NhomPhanTu.NenXuong, Tang = Tang1,
                    Bien = HopCN(nen.XMin, nen.YMin, nen.XMax, nen.YMax), ZMat = 0, Day = mai.DayNen, VatLieu = beTong, ChiuLuc = false,
                });
                if (mai.LopNen.Count > 0) s.ThuocTinh["CacLop"] = string.Join("; ", mai.LopNen);
            }
            if (kc.PhamViVanPhong is (double vx0, double vy0, double vx1, double vy1))
            {
                double e = kc.DamVanPhong.Count > 0 ? kc.DamVanPhong[0].TietDien.B / 2 : 0;
                foreach (var (tang, z) in kc.SanVanPhong)
                {
                    var s = Them(new San3D
                    {
                        Ma = $"SAN/T{tang}", KyHieu = $"S{tang}", Ten = $"Sàn văn phòng tầng {tang} dày {S(kc.SanDay, "0")}", Nhom = NhomPhanTu.SanVanPhong, Tang = MaTang(tang),
                        Bien = HopCN(vx0 - e, vy0 - e, vx1 + e, vy1 + e), ZMat = z, Day = kc.SanDay, VatLieu = beTong,
                    });
                    foreach (var th in kt.OThang.Where(th => tang > th.TangTu && tang <= th.TangDen))
                        s.Lo.Add(HopCN(Math.Min(th.X0, th.X1), Math.Min(th.Y0, th.Y1), Math.Max(th.X0, th.X1), Math.Max(th.Y0, th.Y1)));
                    if (kc.SanThep.DaTinh) s.ThuocTinh["CotThep"] = $"dưới Φ{S(kc.SanThep.PhiDuoi)}a{S(kc.SanThep.BuocDuoi)}, trên Φ{S(kc.SanThep.PhiTren)}a{S(kc.SanThep.BuocTren)}";
                }
            }

            // Sàn dừng ở mặt trong tấm bao che: mép sàn trùng mặt ngoài tường sẽ lộ vệt bê tông trên tường khi xem 3D.
            double tamBao = kt.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.LoaiTam != LoaiTamBaoChe.Khong).Select(w => w.DayTam).DefaultIfEmpty(0).Max();
            if (ntx != null && kc.NhieuTang)
                foreach (var sn in ntx.San)
                {
                    var s = Them(new San3D
                    {
                        Ma = $"SANX/T{sn.Tang}", KyHieu = $"SX{sn.Tang}", Ten = $"{ct.ChuTheoNha("Sàn xưởng")} tầng {sn.Tang} BTCT dày {S(kc.SanXuongDay, "0")}", Nhom = NhomPhanTu.SanXuong, Tang = MaTang(sn.Tang),
                        Bien = HopCN(sn.X0 + tamBao, sn.Y0 + tamBao, sn.X1 - tamBao, sn.Y1 - tamBao), ZMat = sn.Z, Day = kc.SanXuongDay, VatLieu = beTong,
                    });
                    foreach (var lo in sn.Lo) s.Lo.Add(HopCN(lo.X0, lo.Y0, lo.X1, lo.Y1));
                    s.ThuocTinh["HoatTai"] = $"{S(ntx.HoatTaiSan, "0.#")} kN/m²";
                }
            if (ntx?.DocXe is { } docXe && kc.CotDocXe.Count > 0)
            {
                double rongBan = Math.Abs(docXe.YNgoai - docXe.YTrong), yTam = (docXe.YNgoai + docXe.YTrong) / 2;
                var tdBan = TietDienKc.ChuNhat(rongBan, kc.DayBanDoc, ten: $"{S(rongBan, "0")}x{S(kc.DayBanDoc, "0")}");
                int ib = 0;
                foreach (var d in docXe.Doan)
                {
                    ib++;
                    double zc0 = d.Z0 - kc.DayBanDoc / 2, zc1 = d.Z1 - kc.DayBanDoc / 2;
                    var pa = new Diem3(d.X0, yTam, zc0); var pb = new Diem3(d.X1, yTam, zc1);
                    var t = Them(new Thanh3D
                    {
                        Ma = $"DOC/BAN{ib}", KyHieu = $"BD{ib}", Ten = d.LaSan ? $"Sân đỗ dốc xe tầng {d.TangSan}" : $"Bản dốc xe đoạn {ib} (i = {S(d.DoDoc, "0.#")}%)",
                        Nhom = NhomPhanTu.BanDocXe, Tang = Tang1, ViTri = $"X {S(Math.Min(d.X0, d.X1), "0")} – {S(Math.Max(d.X0, d.X1), "0")}",
                        Dau = pa, Cuoi = pb, TdDau = tdBan, TdCuoi = tdBan, VatLieu = beTong, HuongCao = LenVuongGoc((pb - pa).DonVi),
                    });
                    t.ThuocTinh["CaoDo"] = $"{CaoDoChu(d.Z0)} → {CaoDoChu(d.Z1)}";
                }
                foreach (var c in kc.CotDocXe)
                    Them(new Thanh3D
                    {
                        Ma = $"DOC/{c.Ma}", KyHieu = c.Ma, Ten = $"Cột dốc xe {c.Ma}", Nhom = NhomPhanTu.CotDocXe, Tang = Mong, ViTri = $"X = {S(c.X0, "0")}, Y = {S(c.Y0, "0")}",
                        Dau = new Diem3(c.X0, c.Y0, c.Z0), Cuoi = new Diem3(c.X1, c.Y1, c.Z1), TdDau = c.TietDien, TdCuoi = c.TietDien, VatLieu = beTong, HuongCao = new Diem3(0, 1, 0),
                    });
                foreach (var d in kc.DamDocXe)
                {
                    var pa = new Diem3(d.X0, d.Y0, d.Z0 - d.TietDien.H / 2 + kc.DayBanDoc); var pb = new Diem3(d.X1, d.Y1, d.Z1 - d.TietDien.H / 2 + kc.DayBanDoc);
                    Them(new Thanh3D
                    {
                        Ma = $"DOC/{d.Ma}", KyHieu = d.Ma, Ten = $"{d.Loai.ToLowerInvariant()} {d.Ma}", Nhom = NhomPhanTu.DamDocXe, Tang = Tang1, ViTri = $"({S(d.X0, "0")}, {S(d.Y0, "0")}) – ({S(d.X1, "0")}, {S(d.Y1, "0")})",
                        Dau = pa, Cuoi = pb, TdDau = d.TietDien, TdCuoi = d.TietDien, VatLieu = beTong, HuongCao = LenVuongGoc((pb - pa).DonVi),
                    });
                }
            }

            // ─────────── tường ───────────
            double ZSeno = mai.Moc(TenCaoDo.DinhSeno)?.CaoDo ?? double.NaN;
            bool seno = mai.DiemMai == KieuDiemMai.Seno;
            double ZDuoiMai(double y) => mai.Zs(y) - dayMai;
            bool TrongVanPhong(TuongDinhVi w)
            {
                if (kt.VanPhong is not (double x0, double y0, double x1, double y1)) return false;
                var p = (w.Dau + w.Cuoi) * 0.5;
                return w.Loai == LoaiTuong.VanPhong || (p.X > x0 && p.X < x1 && p.Y > y0 && p.Y < y1);
            }
            var phanTuong = new Dictionary<TuongDinhVi, List<Tuong3D>>();
            foreach (var w in kt.Tuong)
            {
                var ds = new List<Tuong3D>();
                double len = w.ChieuDai;
                double z0 = w.Loai == LoaiTuong.BaoChe ? 0 : ZSanTang(w.TangTu);
                string vlXay = w.VatLieu switch
                {
                    VatLieuCat.GachDac => "Gạch đặc", VatLieuCat.GachRong => "Gạch rỗng", VatLieuCat.Block => "Gạch block",
                    VatLieuCat.ThachCao => "Vách thạch cao", VatLieuCat.Panel => "Tấm panel", _ => "Tôn",
                };
                Tuong3D Tao(string hau, NhomPhanTu nhom, double day, Diem2 lech, double zc, List<(double, double)> dinh, string vl, string ten) => new()
                {
                    Ma = $"TUONG/{w.Ma}{hau}", MaGoc = w.Ma, KyHieu = w.Ma, Ten = ten, Nhom = nhom, Tang = MaTang(w.Loai == LoaiTuong.BaoChe ? 1 : w.TangTu),
                    Dau = w.Dau + lech, Cuoi = w.Cuoi + lech, Day = day, ZChan = zc, Dinh = dinh, PhapTuyenTrong = w.PhapTuyenTrong,
                    LoaiTuong = w.Loai, Truc = w.Truc, VatLieu = vl, ChiuLuc = false, BenNgoai = w.Loai == LoaiTuong.BaoChe,
                };
                // Mặt mái chặn đỉnh tường: mặt dưới lớp mái; tường dọc có sênô lên tới đỉnh sênô.
                double ZChanTren(double y) => w.Loai == LoaiTuong.BaoChe && w.Ngang && seno && !double.IsNaN(ZSeno) ? ZSeno : w.Loai == LoaiTuong.BaoChe ? mai.ZDinhTuong(ZDuoiMai(y)) : ZDuoiMai(y);
                if (w.Loai == LoaiTuong.BaoChe)
                {
                    bool coXay = w.CaoXay > 0;
                    if (coXay)
                        ds.Add(Tao("/XAY", NhomPhanTu.TuongXay, w.Day, new Diem2(0, 0), 0, DinhTuong.Dinh(w, w.CaoXay, mai, ZChanTren), vlXay, $"Tường bao {vlXay.ToLowerInvariant()} {S(w.Day, "0")} trục {w.Truc} (cao {S(w.CaoXay, "0")})"));
                    var tam = coXay ? w.PhanTren : w.LoaiTam;
                    if (tam != LoaiTamBaoChe.Khong)
                    {
                        double day = coXay ? Math.Max(w.DayPhanTren, 0.45) : w.Day;
                        // mép ngoài phần tấm trùng mép ngoài tường xây
                        var lech = coXay ? w.PhapTuyenTrong * (-(w.Day - day) / 2) : new Diem2(0, 0);
                        // Tường hồi xây cao quá mép mái: tấm chỉ còn ở phần giữa, dưới nóc.
                        int soTam = 0;
                        foreach (var p in DinhTuong.PhanTren(w, Math.Max(0, w.CaoXay), mai, ZChanTren))
                        {
                            double s0 = p[0].S, s1 = p[p.Count - 1].S;
                            if (s1 - s0 < 1) continue;
                            var t = Tao("/TAM" + (++soTam > 1 ? soTam.ToString() : ""), NhomPhanTu.TuongTam, day, lech, coXay ? w.CaoXay : 0, p.Select(q => (q.S - s0, q.Z)).ToList(), $"Tấm bao che {tam}", $"Tấm bao che {tam} trục {w.Truc}");
                            t.Dau = w.DiemTai(s0) + lech; t.Cuoi = w.DiemTai(s1) + lech;
                            ds.Add(t);
                        }
                    }
                }
                else
                {
                    var nhom = w.Loai == LoaiTuong.VachNgan ? NhomPhanTu.VachNgan : NhomPhanTu.TuongXay;
                    // Văn phòng ngoài xưởng có mái riêng, không bị mái xưởng chặn.
                    bool duoiMai = kt.VungVanPhong is not { NgoaiXuong: true } || !TrongVanPhong(w);
                    var dinh = duoiMai ? DinhTuong.Dinh(w, z0 + w.CaoXay, mai, ZChanTren) : new() { (0, Math.Round(z0 + w.CaoXay, 1)), (len, Math.Round(z0 + w.CaoXay, 1)) };
                    ds.Add(Tao("", nhom, w.Day, new Diem2(0, 0), z0, dinh, vlXay, $"{w.TenLoai} {vlXay.ToLowerInvariant()} {S(w.Day, "0")} {w.Ma} (cao {w.CaoChu})"));
                }
                foreach (var t in ds) t.ThuocTinh["ChieuCaoTuong"] = w.CaoChu;
                foreach (var t in ds.Where(t => t.ChieuDai > 1)) { Them(t); }
                phanTuong[w] = ds.Where(t => t.ChieuDai > 1).ToList();
            }

            // ─────────── cửa ───────────
            int ic = 0;
            foreach (var c in kt.Cua)
            {
                if (c.Loai == LoaiCua.CuaTroi || c.Tuong == null || !phanTuong.TryGetValue(c.Tuong, out var phan) || phan.Count == 0) continue;
                double zb = ZSanTang(c.Tang) + c.CaoDoBau;
                if (c.Tuong.Loai == LoaiTuong.BaoChe) zb = c.CaoDoBau + (c.Tang > 1 ? ZSanTang(c.Tang) : 0);
                double zt = zb + c.Cao;
                var (a, b) = c.KhoangMo;
                // Tường chủ: phần chứa bậu; các phần khác giao với lỗ chỉ khoét lỗ.
                double Lech(Tuong3D t) => (t.Dau - c.Tuong.Dau).Nhan(c.Tuong.Huong); // phần tấm dưới nóc bắt đầu lệch đầu tường
                var chu = phan.FirstOrDefault(t => c.T >= Lech(t) && c.T <= Lech(t) + t.ChieuDai && zb >= t.ZChan - 1 && zb < t.ZDinh(c.T - Lech(t)) - 1) ?? phan.OrderByDescending(t => Math.Min(zt, t.ZDinhMax) - Math.Max(zb, t.ZChan)).First();
                bool di = c.LaCuaDi;
                var cua = Them(new Cua3D
                {
                    Ma = $"CUA/{c.Ma}/{++ic}", KyHieu = c.Ma, Ten = $"{(di ? "Cửa đi" : "Cửa sổ")} {c.Ma} {S(c.Rong, "0")}x{S(c.Cao, "0")} ({c.ViTri})",
                    Nhom = di ? NhomPhanTu.CuaDi : NhomPhanTu.CuaSo, LoaiCua = c.Loai, MaTuong = chu.Ma, Tang = MaTang(c.Tang), TangSo = c.Tang, HaiCanh = c.HaiCanh, BanLe = c.BanLe, HuongMo = c.HuongMo, SoO = (int?)c.SoO ?? 0,
                    Tam = chu.Dau + chu.Huong * (c.T - Lech(chu)), HuongTuong = chu.Huong, PhapTuyenTrong = c.PhapTuyenTrong, Rong = c.Rong, Cao = c.Cao, ZBau = zb,
                    DayTuong = chu.Day, VatLieu = c.VatLieu, ViTri = c.ViTri, ChiuLuc = false, BenNgoai = c.Tuong.Loai == LoaiTuong.BaoChe,
                });
                cua.ThuocTinh["LoaiCua"] = c.Loai.ToString();
                if (c.SoO is { } soO) cua.ThuocTinh["SoOKinh"] = ((int)soO).ToString();
                foreach (var t in phan)
                    if (zt > t.ZChan + 1 && zb < t.ZDinhMax - 1 && b - Lech(t) > 1 && a - Lech(t) < t.ChieuDai - 1)
                        t.Lo.Add(new Lo3D { S0 = a - Lech(t), S1 = b - Lech(t), Z0 = Math.Max(zb, t.ZChan), Z1 = Math.Min(zt, t.ZDinhMax), MaCua = t == chu ? cua.Ma : "" });
            }

            // ─────────── móng, cọc ───────────
            int im = 0;
            foreach (var md in kc.Mong)
            {
                var lm = kc.TimLoaiMong(md.Ma);
                if (lm == null) continue;
                double bx = md.Xoay ? lm.By : lm.Bx, by = md.Xoay ? lm.Bx : lm.By;
                string loai = lm.Loai switch { LoaiMongDinhVi.Coc => "Đài cọc", LoaiMongDinhVi.Bang => "Móng băng", _ => "Móng đơn" };
                var mg = Them(new Mong3D
                {
                    Ma = $"MONG/{md.Ma}/{++im}", KyHieu = md.Ma, Ten = $"{loai} {md.Ma} ({md.ViTri})", Nhom = NhomPhanTu.Mong, Tang = Mong, ViTri = md.ViTri,
                    Loai = lm.Loai, X = md.X, Y = md.Y, Bx = bx, By = by, H = lm.H, ZDay = lm.ZDay, Xoay = md.Xoay, VatLieu = beTong,
                    SuonB = lm.Loai == LoaiMongDinhVi.Bang ? lm.SuonB : 0, SuonH = lm.Loai == LoaiMongDinhVi.Bang ? lm.SuonH : 0,
                });
                double zCo = lm.ZDay + lm.H + (lm.Loai == LoaiMongDinhVi.Bang ? lm.SuonH : 0);
                if (lm.ZMat > zCo + 1)
                    foreach (var (dx, dy) in lm.CotTren)
                        mg.CoMong.Add(new CoMong3D(md.X + (md.Xoay ? dy : dx), md.Y + (md.Xoay ? dx : dy), md.Xoay ? lm.CoBy : lm.CoBx, md.Xoay ? lm.CoBx : lm.CoBy, zCo, lm.ZMat));
                mg.ThuocTinh["KichThuoc"] = $"{S(bx, "0")}x{S(by, "0")}x{S(lm.H, "0")}";
                mg.ThuocTinh["NguonKichThuoc"] = lm.DaThietKe ? "đã tính (ketCau.mong)" : "sơ bộ";
                int ik = 0;
                foreach (var (dx, dy) in lm.Coc)
                {
                    var coc = Them(new Coc3D
                    {
                        Ma = $"COC/{md.Ma}/{im}/{++ik}", KyHieu = "CỌC", Ten = $"Cọc {lm.CoCoc} L = {S(lm.DaiCoc / 1000, "0.#")} m ({md.Ma} {md.ViTri})",
                        Nhom = NhomPhanTu.Coc, Tang = Mong, X = md.X + (md.Xoay ? dy : dx), Y = md.Y + (md.Xoay ? dx : dy), Canh = lm.CanhCoc, Tron = lm.CocTron,
                        ZDinh = lm.ZDay, ZMui = lm.ZDay - lm.DaiCoc, MaDai = mg.Ma, VatLieu = beTong, ViTri = md.ViTri,
                    });
                    mg.MaCoc.Add(coc.Ma);
                }
            }

            // ─────────── trần, đèn ───────────
            foreach (var g in kt.Tran.GroupBy(t => t.Tang))
            {
                int i = 0;
                foreach (var t in g)
                {
                    double day = t.Loai == LoaiTran.Panel ? 50 : 12;
                    var s = Them(new San3D
                    {
                        Ma = $"TRAN/T{t.Tang}/{++i}", KyHieu = TranDinhVi.KyHieu(t.Loai), Ten = $"Trần {TranDinhVi.TenLoai(t.Loai).ToLowerInvariant()} – {t.Phong.Ten} tầng {t.Tang}", Nhom = NhomPhanTu.Tran,
                        Tang = MaTang(t.Tang), Bien = HopCN(t.X0, t.Y0, t.X1, t.Y1), ZMat = t.Z + day, Day = day, ChiuLuc = false, ViTri = t.Phong.Ten,
                        VatLieu = t.Loai == LoaiTran.Panel ? "Panel tôn hai mặt" : t.LaChongAm ? "Thạch cao chống ẩm" : "Thạch cao",
                    });
                    s.ThuocTinh["LoaiTran"] = TranDinhVi.TenLoai(t.Loai);
                    s.ThuocTinh["CaoTran"] = $"{S(t.Cao, "0")} mm";
                    if (t.MauDen == null || t.Den.Count == 0) continue;
                    s.ThuocTinh["Den"] = $"{t.Den.Count} {t.MauDen.Ma}";
                    s.ThuocTinh["DoRoi"] = $"{S(t.LuxDat, "0")} lux (thiết kế {S(t.LuxYeuCau, "0")}, tiêu chuẩn tối thiểu {S(t.LuxTieuChuan, "0")})";
                }
            }
            foreach (var d in kt.CacDen())
            {
                var p = Them(new Den3D
                {
                    Ma = d.Ma, KyHieu = d.Mau.Ma, Ten = $"{d.Mau.Ten} – {d.Cho} tầng {d.Tang}", Nhom = NhomPhanTu.Den, Tang = MaTang(d.Tang), ViTri = d.Cho, ChiuLuc = false,
                    X = d.X, Y = d.Y, ZTren = d.Z, Cao = Math.Max(d.Mau.Cao, 5), RongX = d.RongX, RongY = d.RongY, Tron = d.Mau.Tron,
                });
                p.ThuocTinh["LoaiDen"] = d.Mau.Ten;
                p.ThuocTinh["CongSuat"] = $"{S(d.Mau.CongSuat, "0.#")} W";
                p.ThuocTinh["QuangThong"] = $"{S(d.Mau.QuangThong, "0")} lm";
            }

            // ─────────── phần chưa xuất ───────────
            if (mai.CuaTroi.Any(c => c.Loai != LoaiThongGioMai.NocGio)) kq.ChuaXuat.Add("Cửa trời / mái thông gió trên nóc (có trên bản vẽ và mô hình SketchUp).");
            if (mai.MangXoi.Count > 0) kq.ChuaXuat.Add("Máng xối, sênô, ống thoát nước mái.");
            if (kt.CauThang.Count > 0) kq.ChuaXuat.Add("Cầu thang (có tờ chi tiết; mô hình 3D chỉ để lỗ sàn).");
            if (kc.DamCauTrucDs.Count > 0) kq.ChuaXuat.Add("Ray cầu trục, vai cột (bản mã đỡ dầm cầu trục), giảm chấn cao su của chặn cuối ray, cầu trục.");
            kq.ChuaXuat.Add("Bản mã, bu lông liên kết, bản đế chân cột, cốt thép (chỉ ghi thuộc tính).");
            return kq;
        }

        /// <summary>Véc tơ đơn vị vuông góc trục thanh, hướng lên nhiều nhất (thanh đứng: trục Y).</summary>
        public static Diem3 LenVuongGoc(Diem3 truc)
        {
            var d = truc.DonVi;
            var u = Diem3.TrucZ - d * d.Z;
            if (u.DoDai < 1e-6) return Diem3.TrucY;
            return u.DonVi;
        }

        /// <summary>Chiều dày đứng lớp mái trong mô hình 3D: phần trên xà gồ (tôn + cách nhiệt), tối thiểu 50 mm.</summary>
        public static double DayMai(MoHinhMai mai) => Math.Round(Math.Min(150, Math.Max(50, mai.DayMaiDung - mai.KetCau.XaGoCao / mai.CosAlpha)), 1);

        private static List<Diem2> HopCN(double x0, double y0, double x1, double y1) =>
            new() { new(x0, y0), new(x1, y0), new(x1, y1), new(x0, y1) };
    }
}
