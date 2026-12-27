using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>
    /// Xưởng nhiều tầng: sàn tầng 2…n, dốc xe (cầu dẫn) ngoài nhà lên các tầng kèm cửa cuốn ở sân đỗ mỗi tầng,
    /// buồng thang bộ thoát nạn (số lượng theo khoảng cách thoát nạn QCVN 06:2022, tối thiểu 2), cửa sổ lặp lên các tầng.
    /// </summary>
    public sealed partial class BoTriKienTruc
    {
        private NhieuTangKhaiBao? NT => _ct.KhoiNha.LaNhieuTang ? _ct.KhoiNha.NhieuTang : null;
        /// <summary>Mẫu thang thoát nạn và vị trí từng buồng thang (gốc, U, V) để dựng thang mỗi tầng ở bước cầu thang.</summary>
        private readonly List<(string Ma, CauThangKhaiBao T, Diem2 Goc, Diem2 U, Diem2 V)> _thangXuong = new();
        private const string PathNt = "khoiNha.nhieuTang";

        private void DungNhieuTangTruocCua()
        {
            var nt = NT;
            if (nt == null) return;
            var kq = new NhieuTangDinhVi { SoTang = nt.SoTang };
            _kq.NhieuTang = kq;
            kq.HoatTaiSan = nt.HoatTaiSan ?? (_ct.LaNhaVanPhong ? QuyTacNhaVanPhong.HoatTaiSan : QuyTacNhieuTang.HoatTaiSan);
            kq.NguonHoatTaiSan = nt.HoatTaiSan != null ? $"{PathNt}.hoatTaiSan" : _ct.LaNhaVanPhong ? QuyTacNhaVanPhong.NguonHoatTaiSan : QuyTacNhieuTang.NguonHoatTaiSan;
            // Sàn, dầm sàn: cùng nguồn với kết cấu (ketCau.sanXuong đã tính/khai báo) để kiến trúc tự cập nhật khi kết cấu tính xong.
            var kbSan = _ct.KetCau?.SanXuong;
            kq.DaySan = kbSan?.DaySan ?? nt.DaySan ?? QuyTacNhieuTang.DaySan;
            {
                var doc = _l.TrucDocChinh.ToList(); var ngang = _l.TrucNgangChinh.ToList();
                double lChinh = doc.Zip(doc.Skip(1), (a, b) => b.ToaDo - a.ToaDo).DefaultIfEmpty(6000).Max();
                double lPhu = ngang.Zip(ngang.Skip(1), (a, b) => b.ToaDo - a.ToaDo).DefaultIfEmpty(6000).Max();
                bool thep = _ct.KhoiNha.LoaiKhung == LoaiKhung.ThepTienChe;
                (kq.DamChinhH, kq.DamChinhB, kq.DamPhuH, kq.DamPhuB) = QuyTacNhieuTang.TietDienDamSan(thep, lChinh, lPhu, kbSan);
                bool daTinh = _ct.KetCau?.DaThietKe != null && (thep ? _ct.KetCau.DaThietKe.Thep : _ct.KetCau.DaThietKe.Btct);
                kq.NguonDam = kbSan?.DamChinh is { H: > 0 } ? (daTinh ? "tiết diện đã tính (thuyết minh kết cấu)" : "ketCau.sanXuong người dùng nhập") : "sơ bộ – cập nhật sau khi tính kết cấu";
                double buoc = nt.BuocDamPhu ?? QuyTacNhieuTang.BuocDamPhu;
                for (int j = 0; j + 1 < doc.Count; j++)
                {
                    double a = doc[j].ToaDo, b = doc[j + 1].ToaDo;
                    int n = Math.Max(1, (int)Math.Ceiling((b - a) / buoc - 1e-9));
                    for (int i = 0; i <= n; i++) kq.YDamPhu.Add(Math.Round(a + (b - a) * i / n));
                }
                kq.YDamPhu = kq.YDamPhu.Distinct().OrderBy(y => y).ToList();
            }
            for (int t = 2; t <= nt.SoTang; t++)
                kq.San.Add(new SanTangDinhVi { Tang = t, Z = nt.CaoDoSan(t), X0 = -bc, Y0 = -bc, X1 = L + bc, Y1 = B + bc });
            double zTren = nt.CaoDoSan(nt.SoTang);
            _tb.ThongTin(PathNt, $"{(_ct.LaNhaVanPhong ? "Nhà văn phòng" : "Xưởng")} {nt.SoTang} tầng: sàn {string.Join(", ", kq.San.Select(s => $"tầng {s.Tang} {DinhDang.Mm(s.Z)}"))}; tầng {nt.SoTang} cao tới đỉnh cột {DinhDang.Mm(_ct.KhoiNha.CaoDoDinhCot)}. Hoạt tải sàn {kq.HoatTaiSan:0.##} kN/m² ({kq.NguonHoatTaiSan}).");
            double caoTrenMin = _ct.LaNhaVanPhong ? 3000 : 4000;
            if (_ct.KhoiNha.CaoDoDinhCot - zTren < caoTrenMin)
                _tb.Loi("khoiNha.caoDoDinhCot", $"Đỉnh cột {DinhDang.Mm(_ct.KhoiNha.CaoDoDinhCot)} chỉ cao hơn sàn tầng {nt.SoTang} ({DinhDang.Mm(zTren)}) {DinhDang.Mm(_ct.KhoiNha.CaoDoDinhCot - zTren)}: tầng trên cùng cần ≥ {DinhDang.Met(caoTrenMin)} (tăng caoDoDinhCot hoặc giảm chiều cao tầng).");
            foreach (var c in _ct.CauTruc)
                if (c.CaoDoDinhRay > 0 && c.CaoDoDinhRay - zTren < 3500)
                    _tb.Loi("cauTruc", $"Cầu trục nhịp {c.Nhip}: đỉnh ray {DinhDang.Mm(c.CaoDoDinhRay)} phải nằm ở tầng trên cùng, cao hơn sàn tầng {nt.SoTang} ({DinhDang.Mm(zTren)}) ≥ 3,5 m.");
            if (_ct.KhoiVanPhong != null)
                _tb.CanhBao("khoiVanPhong", "Xưởng nhiều tầng kèm khối văn phòng trong lưới trục: sàn văn phòng và sàn xưởng trùng vùng – nên bỏ khối văn phòng và bố trí phòng trên sàn tầng (vách ngăn).");

            // Tường bao có mặt ở mọi tầng.
            foreach (var w in _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe)) w.TangDen = Math.Max(w.TangDen, nt.SoTang);

            DungDocXe(nt, kq);
            if (_ct.LaNhaVanPhong) DungThangNhaVanPhong(nt, kq); else DungBuongThang(nt, kq);
        }

        // ───────────────────────────── dốc xe ─────────────────────────────

        private void DungDocXe(NhieuTangKhaiBao nt, NhieuTangDinhVi kq)
        {
            var ll = nt.LoiLenCao ?? new LoiLenCaoKhaiBao();
            if (ll.DocXe != true) return;   // mặc định không có dốc xe; chỉ dựng khi khai báo loiLenCao.docXe = true
            string p = PathNt + ".loiLenCao";
            int den = Math.Min(ll.DenTang ?? nt.SoTang, nt.SoTang);
            if (den < 2) { _tb.Loi(p + ".denTang", "Dốc xe phải lên ít nhất tầng 2."); return; }
            var doc = _l.TrucDocChinh.ToList();
            bool dau = ll.MatDocXe == MatDocXe.TrucDau;
            var truc = dau ? doc[0] : doc[doc.Count - 1];
            double rong = ll.RongLanXe ?? QuyTacNhieuTang.RongLanXe, i = ll.DoDoc ?? QuyTacNhieuTang.DoDoc, san = ll.DaiSanTang ?? QuyTacNhieuTang.DaiSanTang;
            if (rong <= 0 || i <= 0 || san <= 0) { _tb.Loi(p, "Bề rộng làn, độ dốc và chiều dài sân tầng của dốc xe phải lớn hơn 0."); return; }
            double go = QuyTacNhieuTang.GoChan;
            double yTrong = dau ? -bc - QuyTacNhieuTang.KheVoiNha : B + bc + QuyTacNhieuTang.KheVoiNha;
            double yNgoai = dau ? yTrong - rong - 2 * go : yTrong + rong + 2 * go;
            var d = new DocXeDinhVi
            {
                Truc = truc.Ten, YTrong = yTrong, YNgoai = yNgoai, RongLanXe = rong, GoChan = go, DoDoc = i, DayBan = QuyTacNhieuTang.DayBanDoc,
                HoatTai = ll.HoatTaiDoc ?? QuyTacNhieuTang.HoatTaiDoc, NguonGioiHan = QuyTacNhieuTang.NguonDoc,
            };
            double x0Doc = ll.XChanDoc ?? 0;
            // Nhà ngắn: dốc 10 % không đủ chỗ → tự tăng độ dốc (không quá giới hạn xe tải) nếu người dùng không khai báo độ dốc.
            if (ll.DoDoc == null)
            {
                double chieuDaiCo = L + bc - x0Doc - (den - 1) * san, cao = nt.CaoDoSan(den);
                if (chieuDaiCo > 0 && cao / chieuDaiCo * 100 > i + 1e-9)
                {
                    double iCan = Math.Ceiling(cao / chieuDaiCo * 100 * 2 + 1e-6) / 2;
                    if (iCan <= QuyTacNhieuTang.DoDocToiDa + 1e-9)
                    {
                        _tb.CanhBao(p + ".doDoc", $"Nhà dài {DinhDang.Met(L)}: dốc {i:0.#} % không đủ chỗ lên tầng {den}; tự tăng độ dốc lên {iCan:0.#} % (≤ {QuyTacNhieuTang.DoDocToiDa:0} % cho xe tải). Kiểm tra loại xe hoặc khai báo loiLenCao.doDoc.");
                        i = iCan; d.DoDoc = i;
                    }
                }
            }
            double x = x0Doc;
            double z = 0;
            for (int t = 2; t <= den; t++)
            {
                double zt = nt.CaoDoSan(t);
                double dai = Math.Ceiling((zt - z) / (i / 100) / 100) * 100;
                d.Doan.Add(new DoanDocDinhVi { X0 = x, X1 = x + dai, Z0 = z, Z1 = zt });
                x += dai;
                d.Doan.Add(new DoanDocDinhVi { X0 = x, X1 = x + san, Z0 = zt, Z1 = zt, TangSan = t });
                x += san; z = zt;
            }
            if (x > L + bc + 1)
            {
                // Không chặn bản vẽ: bỏ dốc xe, báo bằng lời dễ hiểu kèm cách xử lý.
                double iMax = QuyTacNhieuTang.DoDocToiDa, caoDen = nt.CaoDoSan(den);
                double canMax = caoDen / (iMax / 100) + (den - 1) * san;
                _tb.CanhBao(p + ".doDoc", $"Nhà dài {DinhDang.Met(L)} không đủ chỗ cho dốc xe thẳng lên tầng {den}: cao {DinhDang.Met(caoDen)} cần dốc dài {DinhDang.Met(x - x0Doc)} (độ dốc {i:0.#} %), " +
                    $"dốc tối đa {iMax:0} % vẫn cần {DinhDang.Met(canMax)}. Phần mềm BỎ dốc xe, vẫn vẽ các phần khác. Cách xử lý: dùng thang máy chở hàng, giảm số tầng xe lên (denTang), giảm sân tầng, hoặc đặt dốc riêng ngoài nhà.");
                return;
            }
            // Khung đỡ: tại các trục ngang nằm dưới phần dốc cao hơn 1,2 m và ở hai đầu mỗi sân tầng (phần thấp đắp đất, bản trên nền).
            var xs = _l.TrucNgangChinh.Select(t => t.ToaDo).Where(xx => xx >= d.XDau - 1 && xx <= d.XCuoi + 1).ToList();
            foreach (var s in d.Doan.Where(s => s.LaSan)) { xs.Add(s.X0); xs.Add(s.X1); }
            foreach (var xx in xs.Distinct().OrderBy(v => v))
                if (d.ZTai(xx) >= 1200 && !d.KhungDo.Any(k => Math.Abs(k - xx) < 1500)) d.KhungDo.Add(xx);
            d.KhungDo.Sort();

            // Kiểm tra theo QCVN 13:2018 / cấu hình.
            void KT(bool dat, string nd) { d.KiemTra.Add((dat, nd)); if (!dat) _tb.CanhBao(p, "Dốc xe: " + nd); }
            KT(i <= QuyTacNhieuTang.DoDocToiDa + 1e-9, $"độ dốc {i:0.#} % ≤ {QuyTacNhieuTang.DoDocToiDa:0} % (xe tải); QCVN 13:2018 dốc thẳng ≤ 18 %");
            KT(rong >= QuyTacNhieuTang.RongLanXeToiThieu - 1e-9, $"bề rộng làn xe {DinhDang.Mm(rong)} ≥ {DinhDang.Mm(QuyTacNhieuTang.RongLanXeToiThieu)} (một làn một chiều)");
            KT(san >= 12000, $"sân đỗ trước cửa mỗi tầng dài {DinhDang.Met(san)} ≥ 12 m (xe tải 10 m quay đầu lùi vào cửa)");
            kq.DocXe = d;
            _tb.ThongTin(p, $"Dốc xe ngoài nhà dọc trục {truc.Ten}: làn {DinhDang.Mm(rong)} + 2 gờ chắn {DinhDang.Mm(go)}, độ dốc {i:0.#} %, " +
                string.Join("; ", d.Doan.Select(s => s.LaSan ? $"sân tầng {s.TangSan} {DinhDang.Met(s.X0)}–{DinhDang.Met(s.X1)} ở {DinhDang.Mm(s.Z0)}" : $"dốc {DinhDang.Met(s.X0)}–{DinhDang.Met(s.X1)} ({DinhDang.Mm(s.Z0)} → {DinhDang.Mm(s.Z1)})")) +
                $"; {d.KhungDo.Count} khung BTCT đỡ, khe {DinhDang.Mm(QuyTacNhieuTang.KheVoiNha)} với nhà. {QuyTacNhieuTang.NguonDoc}.");

            // Cửa cuốn ở sân đỗ mỗi tầng, tim cửa ở giữa khoảng trống không vướng cột gần tim sân.
            var mat = _mat.First(m => m.Truc == truc.Ten);
            foreach (var s in d.Doan.Where(s => s.LaSan))
            {
                var w = _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.Truc == truc.Ten && w.CoTang(s.TangSan))
                    .FirstOrDefault(w => { double v = w.ThamSo(new Diem2((s.X0 + s.X1) / 2, w.Dau.Y)); return v >= 0 && v <= w.ChieuDai; });
                if (w == null) continue;
                var (fa, fb) = KhoangTrong(w, s.X0 + 500, s.X1 - 500);
                double r = Math.Min(4000, LamXuong100(fb - fa));
                if (r < 3000) { _tb.CanhBao(p, $"Sân đỗ tầng {s.TangSan} (x = {DinhDang.Met(s.X0)}–{DinhDang.Met(s.X1)}) không có khoảng tường trống ≥ 3 m giữa các cột để đặt cửa cuốn."); continue; }
                var c = TaoCua(LoaiCua.CuaCuon, r, 4000, 0, w, Lam50((fa + fb) / 2), s.TangSan, p + " (cửa sân đỗ dốc xe)", true);
                c.ViTri += " – cửa xe từ dốc";
            }
        }

        // ───────────────────────────── buồng thang thoát nạn ─────────────────────────────

        /// <summary>Khoảng cách thoát nạn giới hạn (m) theo Bảng G.3 QCVN 06:2022 (hạng, bậc chịu lửa, cấp kết cấu, khối tích, mật độ, chiều cao tầng).</summary>
        private (double Gh, string CanCu) GioiHanThoatNan(NhieuTangKhaiBao nt)
        {
            var q = RaSoat.QuyTacRaSoat.MacDinh();
            var md = q.MacDinhCongTrinh; var rs = _ct.RaSoat;
            string hang = nt.LoiLenCao?.HangNguyHiemChay ?? rs?.HangNguyHiemChayNo ?? md.HangNguyHiemChayNo;
            string bac = rs?.BacChiuLua ?? (_ct.KhoiNha.LoaiKhung == LoaiKhung.Btct ? md.BacChiuLuaBtct : md.BacChiuLuaThep);
            string cap = rs?.CapNguyHiemKetCau ?? md.CapNguyHiemKetCau;
            // Bảng G.3: tra cho từng tầng (khối tích = L × B × chiều cao tầng, mật độ dòng người = số người / diện tích sàn), lấy giới hạn nhỏ nhất.
            double dienTich = L * B / 1e6;
            double nguoi = _ct.RaSoat?.SoNguoiXuong ?? Math.Ceiling(dienTich / md.DienTichMoiNguoiXuong);
            double matDo = dienTich > 0 ? nguoi / dienTich : 1;
            double? ghMin = null; string moTa = ""; bool coDong = false, khongHan = false;
            for (int t = 1; t <= nt.SoTang; t++)
            {
                double cao = t < nt.SoTang ? nt.CaoTang(t) : _ct.KhoiNha.CaoDoDinhCot - nt.CaoDoSan(nt.SoTang);
                var (tim, gt, mt) = q.KhoangCachThoatNanF5.Tra(hang, bac, cap, dienTich * cao / 1000, matDo, cao / 1000);
                if (!tim) continue;
                coDong = true;
                if (gt == null) { khongHan = true; moTa = mt; continue; }
                if (ghMin == null || gt < ghMin) { ghMin = gt; moTa = $"tầng {t}: {mt}"; }
            }
            string cc = "QCVN 06:2022 Bảng G.3";
            if (!coDong) return (QuyTacNhieuTang.KhoangCachThoatNanMacDinh, cc + $" – không tra được cho hạng {hang}, bậc {bac}, {cap}; tạm lấy {QuyTacNhieuTang.KhoangCachThoatNanMacDinh:0} m");
            if (ghMin == null && khongHan) return (double.PositiveInfinity, cc + $" ({moTa})");
            return (ghMin!.Value, cc + $" ({moTa}) → ≤ {ghMin.Value:0.#} m");
        }

        /// <summary>Số người trên một tầng (raSoat.soNguoiXuong hoặc diện tích / định mức) và số người qua 1 m bề rộng lối ra theo Bảng G.8 QCVN 06:2022.</summary>
        private (double Nguoi, double NguoiMoiMet, string CanCu) SoNguoiThoatNan()
        {
            var q = RaSoat.QuyTacRaSoat.MacDinh();
            var md = q.MacDinhCongTrinh; var rs = _ct.RaSoat;
            string hang = NT?.LoiLenCao?.HangNguyHiemChay ?? rs?.HangNguyHiemChayNo ?? md.HangNguyHiemChayNo;
            string cap = rs?.CapNguyHiemKetCau ?? md.CapNguyHiemKetCau;
            double dt = L * B / 1e6;
            double nguoi = rs?.SoNguoiXuong ?? Math.Ceiling(dt / md.DienTichMoiNguoiXuong - 1e-9);
            string h = hang.ToUpperInvariant();
            double m = h is "A" or "B" ? 85
                : h is "C4" or "D" or "E" ? (cap == "S0" ? 260 : cap == "S1" ? 180 : 130)
                : (cap == "S0" ? 173 : cap == "S1" ? 120 : 85);
            string nguon = rs?.SoNguoiXuong != null ? "raSoat.soNguoiXuong" : $"{dt:0} m² ÷ {md.DienTichMoiNguoiXuong:0} m²/người";
            return (nguoi, m, $"{nguon}; Bảng G.8 hạng {hang}, {cap}: {m:0} người/m");
        }

        /// <summary>Thử chia bậc một đợt thang để biết kích thước mặt bằng (không ghi thông báo).</summary>
        private (double Dai, double Rong, double SDau) KichThuocThang(CauThangKhaiBao t, double H)
        {
            var tbCu = _tb; _tb = new DanhSachThongBao();
            try
            {
                var ct = TaoThang(t, "tam", "TAM", 0, H);
                ct.Goc = new Diem2(0, 0); ct.U = new Diem2(1, 0); ct.V = new Diem2(0, 1);
                XepThang(ct, t, "tam", null, null, buong: true);
                var (x0, y0, x1, y1) = ct.HopBao;
                return (x1 - x0, y1 - y0, x0);
            }
            finally { _tb = tbCu; }
        }

        private static CauThangKhaiBao MauThangThoatNan(NhieuTangKhaiBao nt) => new()
        {
            Loai = LoaiCauThang.HaiVe, VatLieu = VatLieuCauThang.Btct, RongVe = nt.LoiLenCao?.RongVeThang ?? QuyTacNhieuTang.RongVeThang,
            GiengThang = QuyTacNhieuTang.GiengThang, SauChieuToi = QuyTacNhieuTang.SauChieuToi, MoTa = "Thang bộ thoát nạn (buồng thang kín)",
        };

        /// <summary>Bước cột nhỏ nhất (mm) để buồng thang thoát nạn nằm dọc tường ngoài, lọt giữa hai cột; 0 nếu nhà một tầng.
        /// Chừa chỗ cho cột theo trị số cố định để lưới trục không đổi khi tiết diện cột được tính lại.</summary>
        internal static double BuocCotChoThang(CongTrinh ct, QuyTacThietKe qt, QuyTacKienTruc q)
        {
            if (ct.LaNhaVanPhong || ct.KhoiNha.NhieuTang is not { SoTang: >= 2 } nt) return 0;
            var luoi = LuoiTruc.Dung(new[] { 9000.0, 9000.0 }, new[] { 18000.0 });
            var tam = new BoTriKienTruc(ct, luoi, new List<CotDinhVi>(), new List<KheNhietDinhVi>(), qt, q, new DanhSachThongBao());
            double dai = tam.KichThuocThang(MauThangThoatNan(nt), Enumerable.Range(1, nt.SoTang - 1).Max(t => nt.CaoTang(t))).Dai;
            return Math.Ceiling((dai + 2 * QuyTacNhieuTang.DayVachThang + QuyTacNhieuTang.ChuaCotOThang) / 50) * 50;
        }

        private void DungBuongThang(NhieuTangKhaiBao nt, NhieuTangDinhVi kq)
        {
            var ll = nt.LoiLenCao ?? new LoiLenCaoKhaiBao();
            string p = PathNt + ".loiLenCao";
            var (gh, canCu) = GioiHanThoatNan(nt);
            kq.KhoangCachGioiHan = gh; kq.CanCuKhoangCach = canCu;

            // Thang bộ theo bản vẽ mẫu xưởng: BTCT, hai vế song song mặt dọc nhà, giếng 300. Tầng cao cần nhiều bậc hơn thì các vế gấp khúc
            // chồng lên nhau trong cùng buồng thang (XepThang tự chia), mặt bằng không đổi.
            double hMax = Enumerable.Range(1, nt.SoTang - 1).Max(t => nt.CaoTang(t));
            var mau = MauThangThoatNan(nt);
            var (dai, rong, sDau) = KichThuocThang(mau, hMax);

            // Số thang: thang đặt sát hai mặt dọc, cùng hoành độ, cửa buồng thang cách tường bao ~1,3 m.
            // Khoảng cách thoát nạn đo theo đường đi thực trên sàn trống (QCVN 06:2022: theo trục đường thoát nạn) = đường thẳng × hệ số đường đi;
            // điểm xa nhất ở giữa nhà, giữa hai thang: √((B/2 − 1,3)² + (L/2k)²) × hệ số ≤ giới hạn → k nhỏ nhất (≥ 1 mỗi mặt, tối thiểu 2 thang/tầng).
            double ghMm = double.IsInfinity(gh) ? double.MaxValue : gh * 1000 / QuyTacNhieuTang.HeSoDuongDi;
            double ngangXa = Math.Max(0, B / 2 - 1300);
            int k;
            if (ll.SoThangThoatNan is int n && n > 0) k = Math.Max(1, (int)Math.Ceiling(n / 2.0));
            else if (ghMm <= ngangXa + 1000) { k = Math.Max(1, (int)Math.Ceiling(L / 30000.0)); _tb.CanhBao(p, $"Nhà rộng {DinhDang.Met(B)}: điểm giữa nhà cách mặt dọc {DinhDang.Met(B / 2)}, gần bằng giới hạn thoát nạn {gh:0} m – cần thêm thang ở giữa nhà (khai báo kienTruc.cauThang) hoặc tăng bậc chịu lửa."); }
            else
            {
                double nuaKhoang = double.IsInfinity(ghMm) || ghMm == double.MaxValue ? double.MaxValue : Math.Sqrt(ghMm * ghMm - ngangXa * ngangXa);
                k = nuaKhoang == double.MaxValue ? 1 : Math.Max(1, (int)Math.Ceiling(L / (2 * nuaKhoang) - 1e-9));
            }
            var ngang = _l.TrucNgangChinh.ToList();
            var doc = _l.TrucDocChinh.ToList();
            k = Math.Min(k, ngang.Count - 1);
            // Số thang theo bề rộng (QCVN 06:2022 3.2.8 + Bảng G.8): giả thiết một lối ra bị đám cháy chặn, các thang còn lại phải đủ
            // tổng bề rộng = số người trên tầng / số người qua 1 m; tối thiểu 2 lối ra mỗi tầng (3.2.6).
            var (nguoiTang, nguoiMoiMet, canCuRong) = SoNguoiThoatNan();
            double rongCan = nguoiTang / nguoiMoiMet;                       // m
            double rongVe = mau.RongVe!.Value / 1000;
            int nRong = Math.Max(2, (int)Math.Ceiling(rongCan / rongVe - 1e-9) + 1);
            int nThang = ll.SoThangThoatNan is int n2 && n2 > 0 ? Math.Max(2, n2) : Math.Max(2 * k, nRong);
            int k1 = (int)Math.Ceiling(nThang / 2.0), k2 = nThang - k1;
            k1 = Math.Min(k1, ngang.Count - 1); k2 = Math.Min(k2, ngang.Count - 1);
            // 3.2.8: hai lối ra cách nhau ≥ 1/2 đường chéo lớn nhất của tầng (1/3 nếu có sprinkler toàn nhà). Chỉ 2 thang: đặt so le
            // (1/4 và 3/4 chiều dài, hai mặt dọc) nếu khoảng cách thoát nạn vẫn đạt; không thì đặt giữa nhà.
            bool soLe = false, theoMau = false;
            if (k1 == 1 && k2 == 1)
            {
                double yA = 1300, yB = B - 1300;
                double MaxKc(double xa, double xb)
                {
                    double mx = 0;
                    for (double x = 0; x <= L + 1; x += Math.Max(1000, L / 120))
                        for (double y = 0; y <= B + 1; y += Math.Max(1000, B / 60))
                            mx = Math.Max(mx, Math.Min(Math.Sqrt((x - xa) * (x - xa) + (y - yA) * (y - yA)), Math.Sqrt((x - xb) * (x - xb) + (y - yB) * (y - yB))));
                    return mx * QuyTacNhieuTang.HeSoDuongDi;
                }
                // Vị trí theo mẫu: thang ở mặt trục cuối gần 1/4 chiều dài, thang ở mặt trục đầu tại góc cuối nhà.
                double nuaO = L / Math.Max(1, ngang.Count - 1) / 2;
                theoMau = ngang.Count > 4 && MaxKc(L - nuaO, 2.5 * 2 * nuaO) <= ghMm;
                soLe = theoMau || MaxKc(L / 4, 3 * L / 4) <= ghMm;
            }
            bool sprinkler = _ct.RaSoat?.CoSprinkler ?? RaSoat.QuyTacRaSoat.MacDinh().MacDinhCongTrinh.CoSprinkler;
            double cheo = Math.Sqrt(L * L + B * B), cachToiThieu = cheo / (sprinkler ? 3 : 2);
            _tb.ThongTin(p, $"Thang thoát nạn: {nThang} buồng thang BTCT 2 vế song song mặt dọc nhà (vế rộng {DinhDang.Mm(mau.RongVe!.Value)}), {k1} thang ở mặt trục {doc[0].Ten}, {k2} thang ở mặt trục {doc[doc.Count - 1].Ten}{(soLe ? " (đặt so le)" : "")}. " +
                $"Căn cứ: (1) khoảng cách thoát nạn giới hạn {(double.IsInfinity(gh) ? "không hạn chế" : gh.ToString("0.#") + " m")} – {canCu} → cần {2 * k} thang; " +
                $"(2) bề rộng: {nguoiTang:0} người/tầng ÷ {nguoiMoiMet:0} người/m = {rongCan:0.00} m, bỏ 1 thang bị chặn → cần {nRong} thang ({canCuRong}); " +
                $"(3) ≥ 2 lối ra mỗi tầng (3.2.6), hai lối ra cách nhau ≥ {(sprinkler ? "1/3" : "1/2")} đường chéo = {cachToiThieu / 1000:0.#} m (3.2.8). {QuyTacNhieuTang.NguonThang}.");

            var doc0 = _mat.First(m => m.Truc == doc[0].Ten);
            var docN = _mat.First(m => m.Truc == doc[doc.Count - 1].Ten);
            kq.CachHaiLoiRa = cachToiThieu;
            var daDung = new HashSet<int>();
            // Thang người dùng dời được đặt trước để giữ chỗ; không đặt được thì về chỗ phần mềm tự chọn.
            var viec = Enumerable.Range(0, k1).Select(j => (M: doc0, Phia: 1, J: j)).Concat(Enumerable.Range(0, k2).Select(j => (M: docN, Phia: -1, J: j))).Select((x, i) => (x.M, x.Phia, x.J, So: i)).ToList();
            foreach (var x in viec.OrderBy(x => _kt.DoiBuongThang.Any(d => d.Ma == $"TN{x.So + 1}") ? 0 : 1))
            {
                double muc = theoMau ? (x.Phia > 0 ? L : 2.5 * L / (ngang.Count - 1)) : soLe ? (x.Phia > 0 ? L / 4 : 3 * L / 4) : L * (2 * x.J + 1) / (2 * (x.Phia > 0 ? k1 : k2));
                int iDoi = _kt.DoiBuongThang.FindIndex(d => d.Ma == $"TN{x.So + 1}");
                if (iDoi >= 0)
                {
                    var d = _kt.DoiBuongThang[iDoi];
                    int o = ngang.FindIndex(t => t.Ten == d.SangTuTruc);
                    if ((d.SangTruc == doc0.Truc || d.SangTruc == docN.Truc) && o >= 0 && o < ngang.Count - 1
                        && DatThang(d.SangTruc == doc0.Truc ? doc0 : docN, d.SangTruc == doc0.Truc ? 1 : -1, 0, x.So, o)) continue;
                    _tb.CanhBao($"kienTruc.doiBuongThang[{iDoi}]", $"Không dời được buồng thang {d.Ma} sang trục {d.SangTruc}, gian bắt đầu từ trục {d.SangTuTruc}: gian không đủ chỗ giữa hai cột, vướng thang hoặc dốc xe khác. Thang về chỗ phần mềm bố trí.");
                }
                DatThang(x.M, x.Phia, muc, x.So, null);
            }
            int SoThu(string ma) => int.Parse(ma.Substring(2));
            _thangXuong.Sort((a, b) => SoThu(a.Ma).CompareTo(SoThu(b.Ma)));
            var bo = kq.Buong.Where(b => !b.LaThangMay).OrderBy(b => SoThu(b.Ma)).ToList();
            kq.Buong.RemoveAll(b => !b.LaThangMay); kq.Buong.AddRange(bo);

            // Đặt một buồng thang vào gian gần hoành độ muc nhất, hoặc đúng gian chiO. Trả về false khi không có chỗ.
            bool DatThang(Mat m, int phia, double muc, int so, int? chiO)
            {
                var tuong = _kq.Tuong.FirstOrDefault(w => w.Loai == LoaiTuong.BaoChe && w.Truc == m.Truc);
                double dayBao = tuong?.Day ?? 200, yMat = m.ToaDoTruc + phia * (-bc + dayBao);  // mặt trong tường bao
                const double V = QuyTacNhieuTang.DayVachThang;
                {
                    bool TrungDocXe(double a, double b) => kq.DocXe is DocXeDinhVi dx && dx.Truc == m.Truc && dx.Doan.Any(sd => sd.LaSan && Math.Min(sd.X0, sd.X1) < b && Math.Max(sd.X0, sd.X1) > a);
                    // Ô đang có trên bản vẽ người dùng nhập lại được xét trước.
                    string? oGhim = _kt.SuaTay?.OThang is { } og && so < og.Count ? og[so] : null;
                    int UuTien(int ii) => ngang[ii].Ten == oGhim ? 0 : 1;
                    bool DaDungO(int ii) => daDung.Contains(ii * 2 + (phia > 0 ? 0 : 1));
                    // Cột nằm trong lòng buồng thang (cột hồi ở góc nhà) thì bỏ ô đó.
                    bool VuongCot(double a, double b, double yA, double yB) => _cot.Any(q => q.X + q.KichThuocX / 2 > a + 1 && q.X - q.KichThuocX / 2 < b - 1 && q.Y + q.KichThuocY / 2 > Math.Min(yA, yB) + 1 && q.Y - q.KichThuocY / 2 < Math.Max(yA, yB) - 1);

                    // Ô bước cột gần mức nhất, đủ dài cho buồng thang giữa hai cột; vách buồng thang áp sát cột như bản vẽ mẫu.
                    int chon = -1, soO = 1; double xa = 0, xb = 0, yM = yMat, lui = 0;
                    // Đầu có chiếu tới và hai cửa: phía hoành độ nhỏ hay lớn. Ở góc nhà, buồng thang kéo tới tường hồi và cửa nằm ở đầu phía trong như bản vẽ mẫu.
                    bool dauNho = phia < 0, satHoi = false; double xHoi = 0;
                    foreach (int ii in Enumerable.Range(0, ngang.Count - 1).OrderBy(UuTien).ThenBy(ii => Math.Abs((ngang[ii].ToaDo + ngang[ii + 1].ToaDo) / 2 - muc)))
                    {
                        double t0 = ngang[ii].ToaDo, t1 = ngang[ii + 1].ToaDo;
                        if ((chiO != null && ii != chiO) || DaDungO(ii) || TrungDocXe(t0, t1)) continue;
                        double fa = t0, fb = t1;
                        foreach (var q in _cot.Where(q => Math.Abs(q.Y - m.ToaDoTruc) < 1500))
                        {
                            if (q.X < (t0 + t1) / 2 && q.X + q.KichThuocX / 2 > fa) fa = q.X + q.KichThuocX / 2;
                            if (q.X > (t0 + t1) / 2 && q.X - q.KichThuocX / 2 < fb) fb = q.X - q.KichThuocX / 2;
                        }
                        if (fb - fa < dai + V) continue;
                        // Ô góc nhà: bỏ vách sát tường hồi, tường hồi khép buồng thang; cột góc nằm ở góc chiếu nghỉ.
                        bool cuoiNha = ii == ngang.Count - 2, dauNha = ii == 0;
                        if (cuoiNha || dauNha)
                        {
                            var hoi = _mat.FirstOrDefault(q => !q.TheoX && Math.Abs(q.ToaDoTruc - (cuoiNha ? t1 : t0)) < 1);
                            var th = hoi == null ? null : _kq.Tuong.FirstOrDefault(w => w.Loai == LoaiTuong.BaoChe && w.Truc == hoi.Truc);
                            double ah = cuoiNha ? fb - dai : fa, xh = cuoiNha ? t1 + bc - (th?.Day ?? 200) : t0 - bc + (th?.Day ?? 200);
                            double h0 = cuoiNha ? fb : xh, h1 = cuoiNha ? xh : fa;
                            bool cotKhac = _cot.Any(q => q.X + q.KichThuocX / 2 > h0 - 1 && q.X - q.KichThuocX / 2 < h1 + 1 && Math.Abs(q.Y - m.ToaDoTruc) > 1500 && (q.Y - yMat) * phia - q.KichThuocY / 2 < rong + V);
                            if (th != null && !cotKhac && !VuongCot(ah - (cuoiNha ? V : 0), ah + dai + (cuoiNha ? 0 : V), yMat, yMat + phia * (rong + V)))
                            {
                                chon = ii; xa = ah; xb = ah + dai; satHoi = true; xHoi = xh; dauNho = cuoiNha; break;
                            }
                        }
                        if (fb - fa < dai + 2 * V) continue;
                        double a = phia > 0 ? fb - V - dai : fa + V;
                        if (VuongCot(a - V, a + dai + V, yMat, yMat + phia * (rong + V))) continue;
                        chon = ii; xa = a; xb = a + dai; break;
                    }
                    // Bước cột người dùng nhập hẹp hơn buồng thang: thang vẫn nằm dọc tường ngoài, chiếm nhiều bước cột, lùi vào trong qua mép cột giữa;
                    // vách kéo tới tường ngoài. Kèm cảnh báo và bước cột nên dùng.
                    for (int so1 = 2; chon < 0 && so1 <= 4; so1++)
                        foreach (int ii in Enumerable.Range(0, Math.Max(0, ngang.Count - so1)).OrderBy(UuTien).ThenBy(ii => Math.Abs((ngang[ii].ToaDo + ngang[ii + so1].ToaDo) / 2 - muc)))
                        {
                            double t0 = ngang[ii].ToaDo, t1 = ngang[ii + so1].ToaDo, xm = (t0 + t1) / 2;
                            if ((chiO is int co && (co < ii || co >= ii + so1)) || Enumerable.Range(ii, so1).Any(DaDungO) || TrungDocXe(t0, t1) || t1 - t0 - 2 * 600 < dai + 2 * V) continue;
                            lui = 0;
                            foreach (var q in _cot.Where(q => q.X > t0 + 1 && q.X < t1 - 1 && Math.Abs(q.Y - m.ToaDoTruc) < 1500))
                                lui = Math.Max(lui, (q.Y - yMat) * phia + q.KichThuocY / 2 + 100);
                            double y = yMat + phia * lui;
                            if (VuongCot(xm - dai / 2 - V, xm + dai / 2 + V, y, y + phia * (rong + V))) continue;
                            chon = ii; soO = so1; yM = y; xa = xm - dai / 2; xb = xm + dai / 2;
                            break;
                        }
                    if (chon < 0 && chiO != null) return false;
                    if (chon < 0 || soO > 1)
                    {
                        double can = BuocCotChoThang(_ct, _qt, _q), buocMax = ngang.Zip(ngang.Skip(1), (a, b) => b.ToaDo - a.ToaDo).Max(), tong = L + 2 * ChiaBuoc.LuiTrucBien(_ct.KhoiNha);
                        int nBuoc = ChiaBuoc.SoBuocChoThang(tong, can);
                        _tb.CanhBao(p, $"Bước cột {DinhDang.Met(buocMax)} không chứa được thang bộ nằm dọc tường ở mặt trục {m.Truc} (buồng thang dài {DinhDang.Mm(dai + 2 * V)}). Nên lấy bước cột từ {DinhDang.Met(can)} trở lên"
                            + (nBuoc > 0 ? $", ví dụ chia {DinhDang.Met(tong)} thành {nBuoc} bước × {DinhDang.Met(tong / nBuoc)}." : "; nhà ngắn hơn một bước cột như vậy.")
                            + (chon >= 0 ? $" Hiện thang chiếm {soO} bước {ngang[chon].Ten}–{ngang[chon + soO].Ten}, lùi vào trong qua mép cột." : ""));
                    }
                    if (chon < 0) { _tb.CanhBao(p, $"Không tìm được chỗ đủ dài ({DinhDang.Mm(dai + 2 * V)}) để đặt buồng thang ở mặt trục {m.Truc}."); return false; }
                    for (int o = 0; o < soO; o++) daDung.Add((chon + o) * 2 + (phia > 0 ? 0 : 1));

                    // Vế thang song song mặt dọc (U theo X), vế lên sát tường bao.
                    string ma = "TN" + (so + 1);
                    double xaCua = xa, xbCua = xb;   // cửa đứng yên khi người dùng dời vách đầu buồng thang
                    var (mauT, rongT, sDauT, hoNghi) = (mau, rong, sDau, 0.0);
                    if (_kt.SuaTay?.BuongThang.FirstOrDefault(b => b.Ma == ma) is { } sb)
                        DoiVachBuong(sb, nt, hMax, phia, dauNho, !satHoi || dauNho, !satHoi || !dauNho, dai, ref xa, ref xb, ref mauT, ref rongT, ref sDauT, ref hoNghi);
                    double yCuoi = yM + phia * rongT, yVach = yCuoi + phia * V / 2;
                    var u = new Diem2(dauNho ? 1 : -1, 0);
                    var v = new Diem2(0, phia);
                    var goc = new Diem2(dauNho ? xa - sDauT : xb + sDauT, yM);
                    // Góc nhà: tường hồi khép buồng thang nên chiếu nghỉ kéo tới sát tường hồi, không để hở lỗ sau chiếu nghỉ.
                    double hoCn = hoNghi + (satHoi ? Math.Abs(xHoi - (dauNho ? xb : xa)) : 0);
                    if (hoCn > 1)
                    {
                        if (mauT == mau) mauT = MauThangThoatNan(nt);
                        mauT.ChieuNghi ??= new ChieuNghiKhaiBao();
                        mauT.ChieuNghi.Sau = Math.Max(mauT.ChieuNghi.Sau ?? 0, mauT.RongVe!.Value) + hoCn;
                    }
                    _thangXuong.Add((ma, mauT, goc, u, v));
                    double bx0 = satHoi && !dauNho ? xHoi : xa - V, bx1 = satHoi && dauNho ? xHoi : xb + V;
                    var bt = new BuongThangDinhVi { Ma = ma, TrucDau = ngang[chon].Ten, X0 = bx0, X1 = bx1, Y0 = Math.Min(yMat, yCuoi + phia * V), Y1 = Math.Max(yMat, yCuoi + phia * V), ViTri = $"trục {m.Truc}, ô {ngang[chon].Ten}–{ngang[chon + soO].Ten}" };
                    kq.Buong.Add(bt);
                    foreach (var s in kq.San) s.Lo.Add((bt.X0, Math.Min(bt.Y0, m.ToaDoTruc), bt.X1, Math.Max(bt.Y1, m.ToaDoTruc), "buồng thang " + ma));

                    // Vách buồng thang xây gạch 220 suốt các tầng, khép kín với tường ngoài: hai vách đầu (ở góc nhà tường hồi thay một vách) và vách trong.
                    TuongDinhVi Vach(string mv, Diem2 a, Diem2 b, Diem2 nTrong) { var w = new TuongDinhVi { Ma = mv, Loai = LoaiTuong.VachNgan, Dau = a, Cuoi = b, PhapTuyenTrong = nTrong, Day = V, VatLieu = VatLieuCat.GachDac, CaoXay = CaoTuong.BuongThang ?? _ct.KhoiNha.CaoDoDinhCot, TangTu = 1, TangDen = nt.SoTang, Nguon = p + " (buồng thang thoát nạn)" }; _kq.Tuong.Add(w); return w; }
                    if (!satHoi || dauNho) Vach($"VT-{ma}-1", new Diem2(xa - V / 2, yMat), new Diem2(xa - V / 2, yCuoi), new Diem2(1, 0));
                    if (!satHoi || !dauNho) Vach($"VT-{ma}-2", new Diem2(xb + V / 2, yMat), new Diem2(xb + V / 2, yCuoi), new Diem2(-1, 0));
                    var vCua = Vach($"VT-{ma}-3", new Diem2(bx0, yVach), new Diem2(bx1, yVach), new Diem2(0, -phia));
                    // Cửa chống cháy từ sàn vào chiếu tới ở mọi tầng, mở vào buồng thang; tầng 1 có cửa ra thẳng ngoài nhà cũng ở chiếu tới.
                    double rCua = Math.Min(_kt.MauCua.CuaDi.Rong ?? 1200, QuyTacNhieuTang.SauChieuToi - 500), hCua = _kt.MauCua.CuaDi.Cao ?? 2200;
                    // Hai cửa thẳng hàng trong bề sâu chiếu tới; vướng cột giữa (thang chiếm nhiều bước cột) thì dời dần về phía vế thang.
                    double XCua(double cach) => Math.Min(Math.Max(dauNho ? xaCua + cach + rCua / 2 : xbCua - cach - rCua / 2, xa + 50 + rCua / 2), xb - 50 - rCua / 2);
                    bool CuaVuongCot(double x) => _cot.Any(q => Math.Abs(q.Y - m.ToaDoTruc) < 1500 && Math.Abs(q.X - x) < q.KichThuocX / 2 + rCua / 2 + 100);
                    double xCua = XCua(250);
                    for (double cach = 250; cach <= QuyTacNhieuTang.SauChieuToi - rCua - 100; cach += 50) if (!CuaVuongCot(XCua(cach))) { xCua = XCua(cach); break; }
                    for (int t = 1; t <= nt.SoTang; t++)
                    {
                        var c = TaoCua(LoaiCua.CuaThoatHiem, rCua, hCua, 0, vCua, xCua, t, p + " (cửa buồng thang)", true, HuongMoCua.VaoTrong);
                        c.VatLieu = "Cửa thép chống cháy EI 60, tự đóng";
                        c.ChiuLua = QuyTacNhieuTang.ChiuLuaCuaThang;
                        c.ViTri = $"{(t > 1 ? $"tầng {t}, " : "")}buồng thang {ma} ({bt.ViTri})";
                    }
                    var wb = TuongMat(m, xCua);
                    if (wb != null)
                    {
                        var c = TaoCua(LoaiCua.CuaThoatHiem, rCua, hCua, 0, wb, xCua, 1, p + " (lối ra buồng thang)", true, HuongMoCua.RaNgoai);
                        c.VatLieu = "Cửa thép chống cháy EI 60";
                        // Cửa sổ lấy sáng cạnh cửa ra ngoài, phía vế thang; các tầng trên lặp lại cùng vị trí (LapCuaSoNhieuTang).
                        int hs = dauNho ? 1 : -1;
                        CuaSoBuongThang(bt, wb, xCua + hs * (rCua / 2 + QuyTacNhieuTang.CachCuaSoThang), hs, 1, p);
                    }
                    return true;
                }
            }
        }

        /// <summary>Dời các vách buồng thang theo chỗ sửa tay. Thang giữ nguyên chỗ nếu còn lọt, không thì nhích theo vách; chỗ dôi theo chiều dài
        /// chia cho chiếu tới và chiếu nghỉ, theo chiều sâu thì nới (thu) hai vế, phần vế không nới được nữa thành giếng thang.</summary>
        private void DoiVachBuong(SuaBuongThangKhaiBao sb, NhieuTangKhaiBao nt, double hMax, int phia, bool dauNho, bool coVach1, bool coVach2, double dai,
            ref double xa, ref double xb, ref CauThangKhaiBao mau, ref double rong, ref double sDau, ref double hoNghi)
        {
            const double veToiThieu = 1200;
            double n0 = xa + (coVach1 ? sb.Vach1 : 0), n1 = xb + (coVach2 ? sb.Vach2 : 0), sau = phia * sb.Vach3;
            double noi = sau > 0 ? Math.Min(sau / 2, Math.Max(0, n1 - n0 - dai)) : sau / 2;
            var m = MauThangThoatNan(nt);
            double ve = m.RongVe!.Value + noi, gieng = m.GiengThang!.Value + sau - 2 * noi;
            string o = "kienTruc.suaTay.buongThang";
            if (ve < veToiThieu - 0.5)
            {
                _tb.CanhBao(o, $"Buồng thang {sb.Ma}: vách trong dời làm vế thang chỉ còn rộng {DinhDang.Mm(ve)}, dưới {DinhDang.Mm(veToiThieu)}. Giữ buồng thang như phần mềm bố trí.");
                return;
            }
            m.RongVe = ve; m.GiengThang = gieng;
            var (d, r, s) = KichThuocThang(m, hMax);
            if (n1 - n0 < d - 1)
            {
                _tb.CanhBao(o, $"Buồng thang {sb.Ma}: lòng buồng thang còn dài {DinhDang.Mm(n1 - n0)}, thang cần {DinhDang.Mm(d)}. Giữ buồng thang như phần mềm bố trí.");
                return;
            }
            double a = Math.Max(n0, Math.Min(xa, n1 - d)), duDau = a - n0, duCuoi = Math.Max(0, n1 - a - d);
            double duToi = dauNho ? duDau : duCuoi;
            hoNghi = dauNho ? duCuoi : duDau;
            m.SauChieuToi += duToi;
            mau = m; rong = r; sDau = s - duToi; xa = n0; xb = n1;
        }

        /// <summary>Đặt một cửa sổ lấy sáng buồng thang trên tường bao từ hoành độ <paramref name="x0"/> theo hướng <paramref name="huong"/>, tránh cột và nằm gọn trong tầng.</summary>
        private void CuaSoBuongThang(BuongThangDinhVi b, TuongDinhVi w, double x0, int huong, int tang, string p)
        {
            var cs = CfgCua().CuaSoDocNha;
            double r = Math.Min(_kt.MauCua.CuaSo.Rong ?? QuyTacNhieuTang.RongCuaSoThang, 3000), x1 = x0 + huong * r;
            var (ga, gb) = KhoangTrong(w, Math.Max(b.X0 + QuyTacNhieuTang.DayVachThang, Math.Min(x0, x1)), Math.Min(b.X1 - QuyTacNhieuTang.DayVachThang, Math.Max(x0, x1)));
            r = LamXuong100(gb - ga);
            double bau = cs.CaoDoBau > 0 ? cs.CaoDoBau : DinhXayChoCuaSo(w, 600);
            double cao = Math.Min(cs.Cao, DinhCuaToiDa(tang, true) - bau);
            if (cao < 600) { bau = 900; cao = Math.Min(cs.Cao, DinhCuaToiDa(tang, true) - bau); }
            if (r < 600 || cao < 600) return;
            TaoCua(LoaiCua.CuaSo, r, cao, bau, w, (ga + gb) / 2, tang, p + " (cửa sổ buồng thang)", true);
        }

        private static bool LaCuaSoBuongThang(CuaDinhVi c, BuongThangDinhVi b) => c.Loai == LoaiCua.CuaSo && c.Tuong is { Loai: LoaiTuong.BaoChe, Ngang: true } && c.Tam.X > b.X0 && c.Tam.X < b.X1
            && Math.Min(Math.Abs(c.Tam.Y - b.Y0), Math.Abs(c.Tam.Y - b.Y1)) < 1500;

        /// <summary>Chiếu sáng tự nhiên buồng thang: mỗi tầng của mỗi thang phải có ô kính trên tường ngoài đạt diện tích tối thiểu.
        /// Thiếu thì tự thêm cửa sổ ở chỗ tường còn trống; vẫn thiếu (không giáp tường ngoài, vướng cột) thì cảnh báo.</summary>
        private void ChieuSangBuongThang()
        {
            var kq = _kq.NhieuTang; if (kq == null) return;
            string p = PathNt + ".loiLenCao";
            foreach (var b in kq.Buong.Where(b => !b.LaThangMay))
            {
                double Dt(int t) => _kq.Cua.Where(c => c.Tang == t && LaCuaSoBuongThang(c, b)).Sum(c => c.Rong * c.Cao) / 1e6 * QuyTacNhieuTang.TyLeKinhCuaSo;
                for (int t = 1; t <= kq.SoTang; t++)
                {
                    if (Dt(t) >= QuyTacNhieuTang.KinhBuongThangToiThieu) continue;
                    var w = _kq.Tuong.FirstOrDefault(x => x.Loai == LoaiTuong.BaoChe && x.Ngang && x.CoTang(t) && Math.Min(Math.Abs(x.Dau.Y - b.Y0), Math.Abs(x.Dau.Y - b.Y1)) < 1500
                        && Math.Min(x.Dau.X, x.Cuoi.X) < b.X0 && Math.Max(x.Dau.X, x.Cuoi.X) > b.X1);
                    if (w != null)
                    {
                        // Khoảng tường trống dài nhất trong buồng thang ở tầng này.
                        var ban = _kq.Cua.Where(c => c.Tang == t && c.Tuong == w && c.Tam.X > b.X0 - 1000 && c.Tam.X < b.X1 + 1000).Select(c => (c.Tam.X - c.Rong / 2 - 300, c.Tam.X + c.Rong / 2 + 300)).ToList();
                        double x0 = b.X0 + QuyTacNhieuTang.DayVachThang + 200, x1 = b.X1 - QuyTacNhieuTang.DayVachThang - 200;
                        var trong = new List<(double A, double B)>(); double x = x0;
                        foreach (var (a, e) in ban.OrderBy(q => q.Item1)) { if (a > x) trong.Add((x, Math.Min(a, x1))); x = Math.Max(x, e); }
                        if (x < x1) trong.Add((x, x1));
                        if (trong.Count > 0) { var g = trong.OrderByDescending(q => q.B - q.A).First(); if (g.B - g.A >= 600) CuaSoBuongThang(b, w, g.A + Math.Max(0, (g.B - g.A - 2000) / 2), 1, t, p); }
                    }
                    if (Dt(t) < QuyTacNhieuTang.KinhBuongThangToiThieu)
                        _tb.CanhBao(p, $"Buồng thang {b.Ma} ({b.ViTri}) tầng {t}: {(w == null ? "không giáp tường ngoài nên không có chiếu sáng tự nhiên" : $"ô kính chỉ {Dt(t):0.0} m²")}, cần ≥ {QuyTacNhieuTang.KinhBuongThangToiThieu:0.0} m² mỗi tầng ({QuyTacNhieuTang.NguonKinhThang}).");
                }
                if (Enumerable.Range(1, kq.SoTang).All(t => Dt(t) >= QuyTacNhieuTang.KinhBuongThangToiThieu))
                    _tb.ThongTin(p, $"Buồng thang {b.Ma}: có chiếu sáng tự nhiên ở mọi tầng, ô kính nhỏ nhất {Enumerable.Range(1, kq.SoTang).Min(Dt):0.0} m² (cần ≥ {QuyTacNhieuTang.KinhBuongThangToiThieu:0.0} m²).");
            }
        }

        // ───────────────────────────── sau khi tự bố trí cửa ─────────────────────────────

        /// <summary>Cửa sổ / louver tầng 1 trên tường bao lặp lên các tầng (bỏ chỗ trùng cửa của tầng đó), không lặp sau dốc xe.</summary>
        private void LapCuaSoNhieuTang()
        {
            var nt = NT; if (nt == null) return;
            var d = _kq.NhieuTang?.DocXe;
            var goc = _kq.Cua.Where(c => c.Tang == 1 && !c.LaLoiVao && !_cuaSoNep.Contains(c) && c.Loai is LoaiCua.CuaSo or LoaiCua.Louver && c.Tuong?.Loai == LoaiTuong.BaoChe
                && c.CaoDoBau + c.Cao <= nt.CaoTang(1) - 300).ToList();  // chỉ ô cửa nằm gọn trong tầng 1 mới lặp lên tầng trên
            for (int t = 2; t <= nt.SoTang; t++)
                foreach (var c in goc)
                {
                    var w = c.Tuong!;
                    if (!w.CoTang(t)) continue;
                    double s = DocTuong(w, c.Tam);
                    if (_kq.Cua.Any(o => o.Tang == t && o.Tuong == w && Math.Abs(DocTuong(w, o.Tam) - s) < (o.Rong + c.Rong) / 2 + 300)) continue;
                    if (d != null && w.Truc == d.Truc && s > d.XDau - 1000 && s < d.XCuoi + 1000) continue;
                    var n = TaoCua(c.Loai, c.Rong, c.Cao, c.CaoDoBau, w, s, t, c.Nguon, true);
                    n.VatLieu = c.VatLieu;
                }
        }

        private const string NguonLouverTang = "kienTruc.cua (tự bố trí) (louver dọc nhà theo tầng)";

        /// <summary>Xưởng nhiều tầng: phía trên mỗi cửa sổ dọc nhà của từng tầng có một louver, nằm giữa đỉnh cửa sổ và đáy dầm sàn trên. Tầng thấp, không đủ chỗ hở 600 trên và dưới thì thôi.</summary>
        private void LouverDocNhaNhieuTang()
        {
            var nt = NT; if (nt == null) return;
            var cfg = CfgCua(); var lv = cfg.LouverDocNha;
            foreach (var c in _kq.Cua.Where(c => c.TuDong && c.Loai == LoaiCua.CuaSo && !c.LaLoiVao && !_cuaSoNep.Contains(c) && !LoiVaoTrenCao.LaVachKinh(c.VatLieu) && c.Tuong is { Loai: LoaiTuong.BaoChe, Ngang: true }).ToList())
            {
                var w = c.Tuong!; double s = DocTuong(w, c.Tam), r = Math.Min(c.Rong, lv.Rong);
                double duoi = c.CaoDoBau + c.Cao, dinh = DinhCuaToiDa(c.Tang, true);
                if (r < cfg.RongToiThieu || dinh - duoi < lv.Cao + 1200) continue;
                double bau = Math.Round((duoi + dinh - lv.Cao) / 2 / 50) * 50;
                if (_kq.Cua.Any(o => o != c && o.Tang == c.Tang && o.Tuong == w && Math.Abs(DocTuong(w, o.Tam) - s) < (o.Rong + r) / 2 + 100 && o.CaoDoBau < bau + lv.Cao + 100 && bau < o.CaoDoBau + o.Cao + 100)) continue;
                TaoCua(LoaiCua.Louver, r, lv.Cao, bau, w, s, c.Tang, NguonLouverTang, true);
            }
        }

        /// <summary>Phương án cũ đã kéo, đổi cỡ hoặc thêm cửa vào đúng chỗ louver theo tầng: louver nhường chỗ.</summary>
        private void LouverTangNhuongCho() =>
            _kq.Cua.RemoveAll(c => c.TuDong && c.Nguon == NguonLouverTang && _kq.Cua.Any(o => o != c && o.Tuong == c.Tuong && o.Tang == c.Tang
                && Math.Abs(o.T - c.T) < (o.Rong + c.Rong) / 2 && o.CaoDoBau < c.CaoDoBau + c.Cao && c.CaoDoBau < o.CaoDoBau + o.Cao));

        private const string NguonTrenCuaCuon = " (cửa sổ trên cửa cuốn)";

        /// <summary>Ô tường có cửa cuốn ở tầng 1 không có cửa sổ để lặp lên trên: các tầng trên mở cửa sổ như những ô bên cạnh (theo mẫu xưởng 78 × 33 m).
        /// Đầu hồi: cả các ô còn lại của nhịp có cửa cuốn.</summary>
        private void CuaSoTrenCuaCuon(Mat m, IEnumerable<(double A, double B)> cacO, double? rongMax, string nguon)
        {
            var nt = NT; if (nt == null) return;
            var cs = CfgCua().CuaSoDocNha;
            var dx = _kq.NhieuTang?.DocXe;
            foreach (var (a, b) in cacO)
            {
                var w = TuongMat(m, (a + b) / 2);
                if (w == null || VuongBuongThang(m, a, b) || (dx != null && dx.Truc == m.Truc && b > dx.XDau - 1000 && a < dx.XCuoi + 1000)) continue;
                var (fa, fb) = KhoangTrong(w, a, b);
                double r = Math.Min(rongMax ?? 8000, LamXuong100(fb - fa - 2 * 300)), bau = cs.CaoDoBau > 0 ? cs.CaoDoBau : DinhXayChoCuaSo(w, cs.Cao);
                if (r < CfgCua().RongToiThieu || bau + cs.Cao > nt.CaoTang(1) - 300) continue;
                for (int t = 2; t <= nt.SoTang; t++)
                    if (w.CoTang(t)) TaoCua(LoaiCua.CuaSo, r, cs.Cao, bau, w, TamO(a, b, fa, fb, r), t, nguon + NguonTrenCuaCuon, true);
            }
        }

        /// <summary>Thang thoát nạn mỗi tầng (cùng mã cho một buồng thang) + kiểm tra khoảng cách thoát nạn trên từng sàn.</summary>
        private void DungThangNhieuTang()
        {
            var nt = NT; var kq = _kq.NhieuTang;
            if (nt == null || kq == null) return;
            string p = PathNt + ".loiLenCao";
            foreach (var (ma, mau, goc, u, v) in _thangXuong)
                for (int k = 1; k < nt.SoTang; k++)
                {
                    var t = _ct.LaNhaVanPhong ? MauThangVanPhong(nt.CaoTang(k)) : mau;
                    var ct = TaoThang(t, p, ma, nt.CaoDoSan(k), nt.CaoDoSan(k + 1));
                    ct.Goc = goc; ct.U = u; ct.V = v; ct.TangChan = k; ct.TangDinh = k + 1;
                    XepThang(ct, t, p, null, null, buong: true);
                    HoanTatThang(ct, t, p);
                }
            // Khoảng cách thoát nạn: điểm lưới trên sàn mỗi tầng → cửa buồng thang gần nhất, đo theo đường đi trên sàn trống
            // (đường thẳng × hệ số đường đi QuyTacNhieuTang.HeSoDuongDi).
            for (int tang = 1; tang <= nt.SoTang; tang++)
            {
                var cua = _kq.Cua.Where(c => c.Tang == tang && c.Loai == LoaiCua.CuaThoatHiem).Select(c => c.Tam).ToList();
                if (tang == 1) cua.AddRange(_kq.Cua.Where(c => c.Tang == 1 && c.LaCuaDi && c.Tuong?.Loai == LoaiTuong.BaoChe).Select(c => c.Tam));
                if (cua.Count == 0) continue;
                double max = 0;
                for (double x = 0; x <= L + 1; x += Math.Max(1000, L / 120))
                    for (double y = 0; y <= B + 1; y += Math.Max(1000, B / 60))
                    {
                        if (kq.Buong.Any(b => x > b.X0 && x < b.X1 && y > b.Y0 && y < b.Y1)) continue;
                        // Nhà văn phòng đi theo hành lang nên đo gấp khúc; xưởng trống đo thẳng.
                        double dmin = cua.Min(c => _ct.LaNhaVanPhong ? Math.Abs(c.X - x) + Math.Abs(c.Y - y) : Math.Sqrt((c.X - x) * (c.X - x) + (c.Y - y) * (c.Y - y))) * QuyTacNhieuTang.HeSoDuongDi;
                        max = Math.Max(max, dmin);
                    }
                kq.KhoangCachThoatNan.Add((tang, max / 1000));
                if (max / 1000 > kq.KhoangCachGioiHan + 1e-6)
                    _tb.CanhBao(p, $"Tầng {tang}: khoảng cách thoát nạn lớn nhất (theo đường đi trên sàn) {max / 1000:0.#} m > {kq.KhoangCachGioiHan:0} m – thêm thang thoát nạn (soThangThoatNan) hoặc tăng bậc chịu lửa.");
            }
            if (_kt.DoiBuongThang.Count > 0)
            {
                var cuaThang = _kq.Cua.Where(c => c.Tang == 2 && c.GanBuongThang).Select(c => c.Tam).ToList();
                double xaNhat = cuaThang.SelectMany(a => cuaThang.Select(b => (a - b).DoDai)).DefaultIfEmpty(0).Max();
                if (cuaThang.Count > 1 && xaNhat < kq.CachHaiLoiRa)
                    _tb.CanhBao("kienTruc.doiBuongThang", $"Các buồng thang quá gần nhau: hai cửa thang xa nhất cách nhau {DinhDang.Met(Math.Round(xaNhat / 100) * 100)}, cần ít nhất {DinhDang.Met(Math.Ceiling(kq.CachHaiLoiRa / 100) * 100)} (QCVN 06:2022, 3.2.8).");
            }
            if (kq.KhoangCachThoatNan.Count > 0)
                _tb.ThongTin(p, "Khoảng cách thoát nạn lớn nhất: " + string.Join("; ", kq.KhoangCachThoatNan.Select(x => $"tầng {x.Tang} {x.DoDuoc:0.#} m")) + $" (giới hạn {(double.IsInfinity(kq.KhoangCachGioiHan) ? "không hạn chế" : kq.KhoangCachGioiHan.ToString("0") + " m")}).");
        }
    }
}
