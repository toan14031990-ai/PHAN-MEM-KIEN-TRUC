using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;

namespace NhaXuong.Structural.TaiTrong
{
    /// <summary>Cột của một khung ngang: trục dọc, tung độ tâm cột (m), kích thước tiết diện (mm).</summary>
    internal sealed record CotKhung(string TrucDoc, double Y, double H, double B, LoaiCot Loai, bool BienTrai, bool BienPhai)
    {
        public string Ma => "C-" + TrucDoc;
    }

    /// <summary>Khung ngang kèm hình học dùng nội bộ khi đặt tải.</summary>
    internal sealed class KhungNoiBo
    {
        public KhungNgang K { get; init; } = null!;
        public List<CotKhung> Cot { get; } = new();
        /// <summary>Mặt mái cắt bởi khung: mã phần tử – mặt mái.</summary>
        public List<(string Ma, MatMaiDinhVi Mat)> Mai { get; } = new();
        /// <summary>Cửa trời khung đi qua: chỉ số, mã cột trái/phải, mã mái trái/phải.</summary>
        public List<(int So, CuaTroiDinhVi Ct)> CuaTroi { get; } = new();
        public double X => K.X;
        public void Them(string th, string pt, KieuTai kieu, HuongTai h, double a, double b, double q1, double q2, string dg)
        {
            if (Math.Abs(q1) < 1e-9 && Math.Abs(q2) < 1e-9) return;
            K.Tai.Add(new TaiPhanTu { TruongHop = th, PhanTu = pt, Kieu = kieu, Huong = h, A = a, B = b, Q1 = q1, Q2 = q2, DienGiai = dg });
        }
        public void PhanBo(string th, string pt, HuongTai h, double a, double b, double q, string dg) => Them(th, pt, KieuTai.PhanBo, h, a, b, q, q, dg);
        public void TapTrung(string th, string pt, HuongTai h, double a, double p, string dg) => Them(th, pt, KieuTai.TapTrung, h, a, a, p, p, dg);
    }

    /// <summary>Lập toàn bộ tải trọng tiêu chuẩn lên các khung ngang và tổ hợp tải trọng từ mô hình đã dựng. Chưa giải khung (mốc 8).</summary>
    public sealed class LapTaiTrong
    {
        internal readonly MoHinhDaDung M;
        internal readonly CauHinhTaiTrong Ch;
        internal readonly KhaiBaoTaiTrong Kb;
        internal readonly MoHinhMai Mai;
        internal readonly KetQuaTaiTrong Kq = new();
        internal readonly List<KhungNoiBo> Khung = new();
        internal DanhSachThongBao Tb => Kq.ThongBao;
        internal bool LaThep => M.CongTrinh.KhoiNha.LoaiKhung == LoaiKhung.ThepTienChe;
        internal static readonly CultureInfo Vn = CultureInfo.InvariantCulture;

        public LapTaiTrong(MoHinhDaDung m, CauHinhTaiTrong? ch = null, KhaiBaoTaiTrong? kb = null)
        {
            M = m; Ch = ch ?? CauHinhTaiTrong.MacDinh(); Kb = kb ?? new KhaiBaoTaiTrong(); Mai = m.KienTruc.Mai;
        }

        public static KetQuaTaiTrong Lap(MoHinhDaDung m, CauHinhTaiTrong? ch = null, KhaiBaoTaiTrong? kb = null) => new LapTaiTrong(m, ch, kb).Lap();

        public KetQuaTaiTrong Lap()
        {
            Kq.TenCongTrinh = M.CongTrinh.ThongTin.Ten;
            DungKhung();
            var tt = new TinhTinhTai(this); tt.Lap();
            var ht = new TinhHoatTai(this); ht.Lap();
            var gio = new TinhGio(this); gio.Lap();
            var ct = new TinhCauTruc(this); ct.Lap();
            LapDacBiet();
            new LapToHop(this).Lap();
            Kq.Bang.Insert(0, BangThongSo());
            Kq.Bang.Add(BangTruongHop());
            Kq.Bang.Add(BangHinhHocKhung());
            Kq.Bang.Add(BangTaiKhung());
            Kq.Bang.Add(LapToHop.BangToHop(Kq));
            Kq.Bang.Add(BangCanCu());
            return Kq;
        }

        // ───────────────────────────── hình học khung ─────────────────────────────

        internal static double M_(double mm) => mm / 1000.0;
        internal static string So(double v, string f = "0.###") => v.ToString(f, Vn).Replace('.', ',');

        internal double GammaNhom(string nhom) => Ch.TinhTai.HeSoTinCay.TryGetValue(nhom, out var h) ? h.GiaTri : 1.1;

        /// <summary>Mã trường hợp tĩnh tải theo nhóm γf.</summary>
        internal static readonly (string Nhom, string Ma, string Ten)[] NhomTinhTai =
        {
            ("Thep", "TT1", "Tĩnh tải – kết cấu thép (khung, xà gồ, giằng, dầm cầu trục)"),
            ("Btct", "TT2", "Tĩnh tải – kết cấu BTCT"),
            ("Xay", "TT3", "Tĩnh tải – khối xây, tường ngăn"),
            ("NhaMay", "TT4", "Tĩnh tải – vật liệu bao che, cách nhiệt, hoàn thiện sản xuất tại nhà máy"),
            ("CongTruong", "TT5", "Tĩnh tải – lớp hoàn thiện làm tại công trường"),
        };
        internal static string MaTinhTai(string nhom) => NhomTinhTai.First(n => n.Nhom == nhom).Ma;

        internal TruongHopTai ThemTruongHop(string ma, string ten, LoaiTacDong loai, string tacDong, double gamma, string canCu, double gammaCoLoi = 0)
        {
            var th = Kq.TimTruongHop(ma);
            if (th != null) return th;
            th = new TruongHopTai { Ma = ma, Ten = ten, Loai = loai, TacDong = tacDong, GammaF = gamma, GammaFCoLoi = gammaCoLoi, CanCu = canCu };
            Kq.TruongHop.Add(th);
            return th;
        }

        private void DungKhung()
        {
            var nhom = BoTriCot.NhomKhung(M.Cot);
            double xMin = M_(Mai.XMin), xMax = M_(Mai.XMax);
            var xs = nhom.Select(g => M_(g.Key)).ToList();
            for (int i = 0; i < nhom.Count; i++)
            {
                var g = nhom[i];
                string truc = g.First().TrucNgang;
                int cung = nhom.Count(h => h.First().TrucNgang == truc);
                string ten = truc;
                if (cung > 1) ten += nhom.Take(i).Count(h => h.First().TrucNgang == truc) == 0 ? " (trái khe)" : " (phải khe)";
                double xa = i == 0 ? xMin : (xs[i - 1] + xs[i]) / 2, xb = i == nhom.Count - 1 ? xMax : (xs[i] + xs[i + 1]) / 2;
                var k = new KhungNoiBo { K = new KhungNgang { Ten = ten, X = xs[i], XTrai = xa, XPhai = xb, KhungDau = i == 0 || i == nhom.Count - 1 } };
                var cots = g.OrderBy(c => c.Y).ToList();
                for (int j = 0; j < cots.Count; j++)
                {
                    var c = cots[j];
                    k.Cot.Add(new CotKhung(c.TrucDoc, M_(c.Y), c.KichThuocY, c.KichThuocX, c.Loai, j == 0, j == cots.Count - 1));
                }
                foreach (var c in k.Cot)
                {
                    double zt = M_(Mai.Zt(c.Y * 1000));
                    k.K.PhanTu.Add(new PhanTuKhung { Ma = c.Ma, Loai = "Cot", Y0 = c.Y, Z0 = 0, Y1 = c.Y, Z1 = zt, MoTa = $"Cột trục {c.TrucDoc} ({BoTriCot.MaCot(c.Loai)} {c.B:0}×{c.H:0}), chân lấy tại ±0.000" });
                }
                int n = 0;
                foreach (var mat in Mai.Mat.OrderBy(mm => mm.Y0))
                {
                    n++;
                    string ma = "K" + n;
                    k.Mai.Add((ma, mat));
                    k.K.PhanTu.Add(new PhanTuKhung { Ma = ma, Loai = "Keo", Y0 = M_(mat.Y0), Z0 = M_(mat.Zt0), Y1 = M_(mat.Y1), Z1 = M_(mat.Zt1), MoTa = $"Kèo/mái mặt {n} (mặt trên kèo, gồm phần vươn mái)" });
                }
                int s = 0;
                foreach (var ct in Mai.CuaTroi.OrderBy(c => c.YTim))
                {
                    s++;
                    // Đầu nóc gió nằm giữa hai kèo thì dầm phụ truyền tải về cả hai: kèo ngay ngoài đầu nóc gió cũng tính, lấy trọn dải tải của nó (thiên về an toàn).
                    bool quaDamPhu = ct.Loai == LoaiThongGioMai.NocGio;
                    double truoc = quaDamPhu && i > 0 ? xs[i - 1] : xs[i], sau = quaDamPhu && i + 1 < xs.Count ? xs[i + 1] : xs[i];
                    if (sau * 1000 < ct.X0 + (sau > xs[i] ? 1 : -1) || truoc * 1000 > ct.X1 - (truoc < xs[i] ? 1 : -1)) continue;
                    k.CuaTroi.Add((s, ct));
                    // Nóc gió: trụ đứng trong họng gió, kèo nóc vươn tới mép mái nóc và hạ theo dốc; cửa trời: đố ở mép họng.
                    bool nocGio = ct.Loai == LoaiThongGioMai.NocGio;
                    double rTru = nocGio ? HinhNocGio.TimTru(ct) : ct.Rong / 2, zc = nocGio ? M_(Mai.Zs(ct.YTim - rTru)) : M_(ct.ZChan), zd = zc + M_(ct.Cao);
                    double yt = M_(ct.YTim - rTru), yp = M_(ct.YTim + rTru), v = nocGio ? M_(ct.Rong / 2 + ct.Vuon - rTru) : M_(ct.Vuon);
                    double zMep = nocGio ? zd - v * Mai.DoDoc / 100 : zd;
                    string tenCt = ct.Ten.ToLowerInvariant();
                    k.K.PhanTu.Add(new PhanTuKhung { Ma = $"CTD{s}-T", Loai = "CuaTroiDung", Y0 = yt, Z0 = zc, Y1 = yt, Z1 = zd, MoTa = $"{(nocGio ? "Trụ" : "Đố")} {tenCt} {s} phía trái" });
                    k.K.PhanTu.Add(new PhanTuKhung { Ma = $"CTD{s}-P", Loai = "CuaTroiDung", Y0 = yp, Z0 = zc, Y1 = yp, Z1 = zd, MoTa = $"{(nocGio ? "Trụ" : "Đố")} {tenCt} {s} phía phải" });
                    k.K.PhanTu.Add(new PhanTuKhung { Ma = $"CTM{s}-T", Loai = "MaiCuaTroi", Y0 = yt - v, Z0 = zMep, Y1 = M_(ct.YTim), Z1 = M_(ct.ZDinh), MoTa = $"Mái {tenCt} {s} trái" });
                    k.K.PhanTu.Add(new PhanTuKhung { Ma = $"CTM{s}-P", Loai = "MaiCuaTroi", Y0 = M_(ct.YTim), Z0 = M_(ct.ZDinh), Y1 = yp + v, Z1 = zMep, MoTa = $"Mái {tenCt} {s} phải" });
                }
                Khung.Add(k);
                Kq.Khung.Add(k.K);
            }
            Tb.ThongTin("", $"Lập tải cho {Khung.Count} khung ngang (mỗi hàng cột khung một khung, kể cả cột đôi tại khe nhiệt); bề rộng nhận tải lấy đến giữa hai khung kề, khung đầu hồi lấy đến mép mái.");
        }

        /// <summary>Hộp mặt ngoài bao che (m).</summary>
        internal (double X0, double Y0, double X1, double Y1) HopNha => (M_(M.KienTruc.Nen.XMin), M_(M.KienTruc.Nen.YMin), M_(M.KienTruc.Nen.XMax), M_(M.KienTruc.Nen.YMax));

        /// <summary>Phần giao của dải [a, b] với [c, d].</summary>
        internal static double Giao(double a, double b, double c, double d) => Math.Max(0, Math.Min(b, d) - Math.Max(a, c));

        // ───────────────────────────── tải đặc biệt ─────────────────────────────

        private void LapDacBiet()
        {
            int i = 0;
            foreach (var d in Kb.DacBiet)
            {
                i++;
                string ma = $"DB{i}";
                ThemTruongHop(ma, $"Tải đặc biệt: {d.Ten}", LoaiTacDong.DacBiet, ma, 1.0, "người dùng khai báo (taiTrong.dacBiet), γf = 1 trong tổ hợp đặc biệt (TCVN 2737:2023 6.5)");
                Kq.TacDong.Add(new TacDong { Ma = ma, Ten = d.Ten, Loai = LoaiTacDong.DacBiet, BienThe = { new BienThe { Ten = ma, ThanhPhan = { (ma, 1.0) } } } });
                foreach (var k in Khung)
                {
                    if (!string.IsNullOrEmpty(d.Khung) && !k.K.Ten.StartsWith(d.Khung!)) continue;
                    if (k.K.Tim(d.PhanTu) == null) { Tb.CanhBao($"taiTrong.dacBiet[{i - 1}].phanTu", $"Khung {k.K.Ten} không có phần tử '{d.PhanTu}'."); continue; }
                    k.TapTrung(ma, d.PhanTu, d.Huong == "Dung" ? HuongTai.Dung : HuongTai.Ngang, M_(d.ViTri), d.GiaTri, d.Ten);
                }
            }
        }

        // ───────────────────────────── bảng ─────────────────────────────

        private BangTinh BangThongSo()
        {
            var ct = M.CongTrinh;
            var b = new BangTinh { Ten = "ThongSo", TieuDe = $"THÔNG SỐ LẬP TẢI – {ct.ThongTin.Ten}", Cot = { "Thông số", "Giá trị", "Đơn vị", "Ghi chú" }, DoRong = { 46, 18, 10, 90 } };
            b.Them("Tiêu chuẩn", Ch.TieuChuan, "", "");
            b.Them("Loại khung", LaThep ? "Thép tiền chế" : "BTCT", "", "");
            b.Them("Nhịp", string.Join(" + ", ct.KhoiNha.Nhip.Select(n => So(M_(n)))), "m", "");
            b.Them("Chiều dài nhà (giữa trục biên)", M_(M.LuoiTruc.ChieuDai), "m", $"{M.BuocCot.Count} bước cột");
            b.Them("Cao độ đỉnh cột", M_(Mai.CaoDoDinhCot), "m", "");
            b.Them("Đỉnh mái", M_(Mai.DinhMai), "m", "");
            b.Them("Độ dốc mái", Mai.DoDoc, "%", $"α = {So(Math.Atan(Mai.DoDoc / 100) * 180 / Math.PI, "0.00")}°");
            b.Them("Số khung ngang", Khung.Count, "khung", "");
            b.Them("Số trường hợp tải", Kq.TruongHop.Count, "", "");
            b.Them("Số tổ hợp", Kq.ToHop.Count, "", string.Join("; ", Kq.ToHop.GroupBy(t => t.Loai).Select(g => $"{TenLoaiToHop(g.Key)}: {g.Count()}")));
            foreach (var g in Ch.GhiChu) b.GhiChu.Add(g);
            b.GhiChu.Add("Quy ước: Y theo phương ngang nhà (từ trục A), Z cao độ, X dọc nhà (từ trục 1). Tải ngang dương theo chiều +Y; tải đứng dương hướng xuống; tải pháp tuyến dương ép vào mặt.");
            b.GhiChu.Add("Phần mềm là công cụ hỗ trợ: kỹ sư có chứng chỉ phải kiểm tra số liệu, giả định và ký.");
            return b;
        }

        internal static string TenLoaiToHop(LoaiToHop l) => l switch
        {
            LoaiToHop.CoBan => "cơ bản (TTGH I)",
            LoaiToHop.CoBanTinhTaiCoLoi => "cơ bản, tĩnh tải có lợi (nhổ/lật)",
            LoaiToHop.TieuChuan => "tiêu chuẩn (TTGH II)",
            _ => "đặc biệt",
        };

        private BangTinh BangTruongHop()
        {
            var b = new BangTinh { Ten = "TruongHopTai", TieuDe = "DANH SÁCH TRƯỜNG HỢP TẢI (GIÁ TRỊ TIÊU CHUẨN)", Cot = { "Mã", "Tên", "Loại", "Tác động", "γf", "γf có lợi", "Căn cứ" }, DoRong = { 10, 70, 18, 12, 8, 10, 100 } };
            foreach (var t in Kq.TruongHop)
                b.Them(t.Ma, t.Ten, t.Loai switch { LoaiTacDong.ThuongXuyen => "Thường xuyên", LoaiTacDong.DacBiet => "Đặc biệt", _ => "Tạm thời ngắn hạn" }, t.TacDong, t.GammaF, t.GammaFCoLoi > 0 ? t.GammaFCoLoi : null, t.CanCu);
            b.GhiChu.Add("Phương án của một tác động (các trường hợp loại trừ nhau, hệ số nhiều cầu trục, lực hãm ±):");
            foreach (var td in Kq.TacDong)
                b.GhiChu.Add($"  {td.Ma} – {td.Ten}: " + string.Join(" | ", td.BienThe.Select(v => string.Join(" + ", v.ThanhPhan.Select(p => (Math.Abs(p.HeSo - 1) < 1e-9 ? "" : So(p.HeSo, "0.###") + "×") + p.Ma)))));
            return b;
        }

        private BangTinh BangHinhHocKhung()
        {
            var b = new BangTinh { Ten = "HinhHocKhung", TieuDe = "HÌNH HỌC KHUNG NGANG (m)", Cot = { "Khung", "X", "Dải nhận tải từ", "đến", "Bề rộng", "Phần tử", "Loại", "Y0", "Z0", "Y1", "Z1", "Mô tả" }, DoRong = { 14, 8, 10, 8, 9, 10, 12, 8, 8, 8, 8, 60 } };
            foreach (var k in Kq.Khung)
                foreach (var p in k.PhanTu)
                    b.Them(k.Ten, R(k.X), R(k.XTrai), R(k.XPhai), R(k.BeRongTai), p.Ma, p.Loai, R(p.Y0), R(p.Z0), R(p.Y1), R(p.Z1), p.MoTa);
            return b;
        }

        private BangTinh BangTaiKhung()
        {
            var b = new BangTinh
            {
                Ten = "TaiKhung", TieuDe = "TẢI TIÊU CHUẨN LÊN KHUNG NGANG (kN, kN/m, kNm; vị trí m)",
                Cot = { "Khung", "Trường hợp", "Phần tử", "Kiểu", "Hướng", "Từ (m)", "Đến (m)", "q1 / P / M", "q2", "Hợp lực (kN)", "Diễn giải" },
                DoRong = { 14, 10, 10, 10, 11, 8, 8, 11, 10, 11, 90 },
            };
            foreach (var k in Kq.Khung)
                foreach (var t in k.Tai)
                    b.Them(k.Ten, t.TruongHop, t.PhanTu, t.Kieu switch { KieuTai.PhanBo => "phân bố", KieuTai.TapTrung => "tập trung", _ => "mô men" },
                        t.Huong switch { HuongTai.Dung => "đứng", HuongTai.Ngang => "ngang Y", _ => "pháp tuyến" },
                        R(t.A), t.Kieu == KieuTai.PhanBo ? R(t.B) : null, R(t.Q1), t.Kieu == KieuTai.PhanBo ? R(t.Q2) : null, t.Kieu == KieuTai.MoMen ? null : R(t.HopLuc(k.Tim(t.PhanTu))), t.DienGiai);
            b.GhiChu.Add("Đứng: + hướng xuống; trên kèo phân bố theo hình chiếu bằng (m theo Y), trên cột theo chiều cao (m theo Z).");
            b.GhiChu.Add("Ngang Y: + theo chiều từ trục A sang trục cuối. Pháp tuyến: + ép vào mặt (hướng vào trong nhà), phân bố trên chiều dài thật của mặt xiên; 'Từ', 'Đến' ghi theo toạ độ Y.");
            b.GhiChu.Add("Mô men: + ngược chiều kim đồng hồ khi nhìn khung với Y sang phải, Z lên trên.");
            return b;
        }

        private BangTinh BangCanCu()
        {
            var b = new BangTinh { Ten = "CanCu", TieuDe = "CĂN CỨ CÁC HỆ SỐ, BẢNG TRA (tệp cấu hình tai_trong.json)", Cot = { "Mục", "Căn cứ / ghi chú" }, DoRong = { 40, 150 } };
            foreach (var kv in Ch.TinhTai.HeSoTinCay) b.Them($"γf tĩnh tải – {kv.Key} = {So(kv.Value.GiaTri)}", kv.Value.Nguon);
            b.Them($"γf có lợi = {So(Ch.TinhTai.HeSoCoLoi.GiaTri)}", Ch.TinhTai.HeSoCoLoi.Nguon);
            foreach (var kv in Ch.TinhTai.TrongLuongRieng) b.Them($"Trọng lượng riêng {kv.Key} = {So(kv.Value.GiaTri)} kN/m³", kv.Value.Nguon);
            b.Them("Tôn – hệ số sóng", Ch.TinhTai.HeSoSongTon.Nguon);
            foreach (var kv in Ch.TinhTai.Panel) b.Them($"Panel {kv.Key}", kv.Value.Nguon);
            b.Them("Xà gồ + giằng mái", Ch.TinhTai.XaGoVaGiangMai.Nguon);
            b.Them("Xà gồ tường", Ch.TinhTai.XaGoTuong.Nguon);
            b.Them("Tiết diện I chưa nhập đủ", Ch.TinhTai.TietDienI.Nguon);
            b.Them("Dầm cầu trục", Ch.TinhTai.NguonDamCauTruc);
            b.Them("Sàn BTCT", Ch.TinhTai.San.NguonDayBan);
            b.Them("Hoạt tải mái", Ch.HoatTai.Mai.Nguon);
            foreach (var c in Ch.HoatTai.CongNang) b.Them($"Hoạt tải {c.Ma} – {c.Ten}", c.Nguon);
            b.Them("Hoạt tải sàn thao tác", Ch.HoatTai.SanThaoTac.Nguon);
            b.Them("Gió – W0", Ch.Gio.NguonW0);
            b.Them("Gió – tiểu vùng A", Ch.Gio.NguonGiamTieuVungA);
            b.Them("Gió – chu kỳ lặp", Ch.Gio.HeSoChuKyLap.Nguon);
            b.Them("Gió – k(ze)", Ch.Gio.NguonDiaHinh);
            b.Them("Gió – ze", Ch.Gio.NguonZe);
            b.Them("Gió – Gf", Ch.Gio.Gf.Nguon);
            b.Them("Gió – γf", Ch.Gio.GammaF.Nguon);
            b.Them("Gió – ci", Ch.Gio.NguonCi);
            b.Them("Gió – tường", Ch.Gio.NguonTuong);
            b.Them("Gió – mái", Ch.Gio.NguonMai);
            b.Them("Gió – nhà nhiều nhịp", Ch.Gio.CeMaiNhipSau.Nguon);
            b.Them("Gió – cửa trời", Ch.Gio.CuaTroi.Nguon);
            b.Them("Cầu trục – γf", Ch.CauTruc.GammaF.Nguon);
            b.Them("Cầu trục – hệ số động", Ch.CauTruc.HeSoDong.Nguon);
            b.Them("Cầu trục – hãm ngang", Ch.CauTruc.HamNgangMocMem.Nguon);
            b.Them("Cầu trục – hãm dọc", Ch.CauTruc.HamDoc.Nguon);
            b.Them("Cầu trục – số cầu trục", Ch.CauTruc.NguonSoCauTruc);
            b.Them("Cầu trục – tổ hợp nhiều cầu trục", Ch.CauTruc.NguonTohopCauTruc);
            b.Them("Cầu trục – catalogue", Ch.CauTruc.NguonCatalogue);
            b.Them("Tổ hợp cơ bản", Ch.ToHop.NguonPsiNganHan);
            b.Them("Tổ hợp đặc biệt", Ch.ToHop.NguonPsiDacBiet);
            return b;
        }

        internal static double R(double v) => Math.Round(v, 3);
    }
}
