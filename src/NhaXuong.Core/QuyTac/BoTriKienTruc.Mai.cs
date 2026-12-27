using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Mốc 3: dựng mái (mặt mái, nóc, vươn, sênô), máng xối và ống thoát nước, cửa trời, tấm lấy sáng,
    /// kết cấu sơ bộ để vẽ mặt cắt, các mốc cao độ và kiểm tra khe hở cầu trục, độ dốc tối thiểu.</summary>
    public sealed partial class BoTriKienTruc
    {
        private static string So(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');
        private static string Cot3(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);

        private void DungMai()
        {
            var k = _ct.KhoiNha;
            var km = _kt.Mai ?? new MaiKhaiBaoKt();
            var q = _q.Mai;
            var doc = _l.TrucDocChinh.ToList();
            var ngang = _l.TrucNgangChinh.ToList();
            const string p = "kienTruc.mai";
            var mai = new MoHinhMai
            {
                Dang = km.Dang ?? (doc.Count > 2 ? q.DangNhieuNhip : q.DangMotNhip),
                DoDoc = km.DoDoc ?? k.DoDocMai,
                DiemMai = km.DiemMai ?? q.DiemMai,
                VuonMai = km.VuonMai ?? q.VuonMai,
                VuonMaiHoi = km.VuonMaiHoi ?? q.VuonMaiHoi,
                CaoSeno = km.CaoSeno ?? q.CaoSeno,
                LoaiTon = km.Ton?.Loai ?? q.Ton.Loai,
                DayTon = km.Ton?.Day ?? q.Ton.Day,
                CachNhiet = km.CachNhiet ?? q.CachNhiet,
                Luoi = km.Luoi ?? q.Luoi,
                CaoDoDinhCot = k.CaoDoDinhCot,
            };
            string mau = km.Ton?.MauSac ?? q.Ton.MauSac, maMau = km.Ton?.MaMau ?? q.Ton.MaMau;
            mai.MauTon = string.IsNullOrWhiteSpace(maMau) ? mau : $"{mau} (mã {maMau})";
            _kq.Mai = mai;

            if (km.DoDoc is double dd && (dd <= 0 || dd > 100)) { _tb.Loi(p + ".doDoc", "Độ dốc mái phải lớn hơn 0 và không quá 100 %."); mai.DoDoc = k.DoDocMai; }
            if (mai.VuonMai < 0) { _tb.Loi(p + ".vuonMai", "Vươn mái không được âm."); mai.VuonMai = 0; }
            if (mai.VuonMaiHoi < 0) { _tb.Loi(p + ".vuonMaiHoi", "Vươn mái đầu hồi không được âm."); mai.VuonMaiHoi = 0; }
            if (mai.DayTon <= 0) _tb.Loi(p + ".ton.day", "Chiều dày tôn phải lớn hơn 0.");
            bool thapDau = true;
            if (km.PhiaThap != null)
            {
                if (km.PhiaThap is "Dau" or "Cuoi") thapDau = km.PhiaThap == "Dau";
                else _tb.Loi(p + ".phiaThap", $"Phía thấp '{km.PhiaThap}' không hợp lệ. Chỉ chấp nhận: Dau (phía trục {doc[0].Ten}), Cuoi (phía trục {doc[doc.Count - 1].Ten}).");
            }
            if (mai.Dang == DangMai.NhieuNhipMangXoiGiua && doc.Count == 2) mai.Dang = DangMai.HaiMaiDoc;

            // Độ dốc tối thiểu theo loại tôn.
            double dMin = q.DoDocMin(mai.LoaiTon);
            if (mai.DoDoc < dMin - 1e-9)
                _tb.CanhBao(km.DoDoc != null ? p + ".doDoc" : "khoiNha.doDocMai",
                    $"Độ dốc mái {So(mai.DoDoc)}% nhỏ hơn mức tối thiểu {So(dMin)}% của tôn {TenLoaiTon(mai.LoaiTon)}{(q.NguonDoDocToiThieu != "" ? " (" + q.NguonDoDocToiThieu + ")" : "")}.");

            mai.KetCau = TinhKetCau();
            double i = mai.DoDoc / 100, H = k.CaoDoDinhCot;
            mai.DaySongTon = q.DaySongTon;
            mai.DayMaiDung = (q.XaGoCao + mai.DaySongTon) / mai.CosAlpha;
            mai.DaySeno = 220;

            if (km.TuongChanMai == true) DungChanMai(mai, km);
            // Mép mái theo X: vươn qua mặt ngoài tường hồi; có tường chắn mái thì dừng ở mặt trong tấm tường.
            double eHoi = mai.ChanMai is { } cm ? -cm.LungTam : mai.VuonMaiHoi;
            mai.XMin = -bc - eHoi; mai.XMax = L + bc + eHoi;
            var qcm = _q.Mai.ChanMai;
            var mxB = MangXoiCauHinh(_kt.MangXoi, mai.ChanMai == null ? _q.MangXoi.Bien : new MangXoiKhaiBao { Rong = qcm.MangRong, Sau = qcm.MangThanhMai, DoDoc = _q.MangXoi.Bien.DoDoc, VatLieu = qcm.MangVatLieu }, "kienTruc.mangXoi");
            var mxG = MangXoiCauHinh(_kt.MangXoiGiua, _q.MangXoi.Giua, "kienTruc.mangXoiGiua");
            bool seno = mai.DiemMai == KieuDiemMai.Seno;
            // Khoảng từ trục biên ra mép mái (dương = ra ngoài): phía thấp có máng xối, phía cao chỉ có diềm.
            double eThap = seno ? bc - mai.DaySeno - mxB.Rong!.Value / 2 : bc + mai.VuonMai;
            double eCao = seno ? bc - mai.DaySeno : bc + mai.VuonMai;
            if (mai.ChanMai is { } cmy)
            {
                // Kèo chạy tới mặt ngoài cột biên; tôn mái dừng ở lòng máng (phía thấp) hoặc sát mặt trong tường (phía cao).
                eThap = eCao = 0;
                cmy.MangDen = cmy.MangTu + mxB.Rong!.Value;
                bool motDoc = mai.Dang is DangMai.MotMaiDoc or DangMai.RangCua;
                double thap = cmy.MepTon - bc, cao = cmy.TruTu - bc;
                mai.MepTon0 = motDoc && !thapDau ? cao : thap;
                mai.MepTon1 = B - (motDoc && thapDau ? cao : thap);
            }

            void Mat(double y0, double y1, double z0, double z1) => mai.Mat.Add(new MatMaiDinhVi { Y0 = y0, Y1 = y1, Zt0 = z0, Zt1 = z1 });
            switch (mai.Dang)
            {
                case DangMai.HaiMaiDoc:
                {
                    double yr = B / 2;
                    Mat(-eThap, yr, H - i * eThap, H + i * yr);
                    Mat(yr, B + eThap, H + i * (B - yr), H - i * eThap);
                    mai.Noc.Add(yr);
                    break;
                }
                case DangMai.NhieuNhipMangXoiGiua:
                    for (int j = 0; j + 1 < doc.Count; j++)
                    {
                        double y0 = doc[j].ToaDo, y1 = doc[j + 1].ToaDo, yr = (y0 + y1) / 2;
                        double a = j == 0 ? -eThap : y0, b = j == doc.Count - 2 ? B + eThap : y1;
                        Mat(a, yr, H - i * (y0 - a), H + i * (yr - y0));
                        Mat(yr, b, H + i * (y1 - yr), H - i * (b - y1));
                        mai.Noc.Add(yr);
                    }
                    break;
                case DangMai.MotMaiDoc:
                    if (thapDau) Mat(-eThap, B + eCao, H - i * eThap, H + i * (B + eCao));
                    else Mat(-eCao, B + eThap, H + i * (B + eCao), H - i * eThap);
                    break;
                case DangMai.RangCua:
                    for (int j = 0; j + 1 < doc.Count; j++)
                    {
                        double y0 = doc[j].ToaDo, y1 = doc[j + 1].ToaDo;
                        bool dau = j == 0, cuoi = j == doc.Count - 2;
                        if (thapDau) { double a = dau ? -eThap : y0, b = cuoi ? B + eCao : y1; Mat(a, b, H - i * (y0 - a), H + i * (b - y0)); }
                        else { double a = dau ? -eCao : y0, b = cuoi ? B + eThap : y1; Mat(a, b, H + i * (y1 - a), H - i * (b - y1)); }
                    }
                    break;
            }
            mai.YMin = mai.Mat.Min(m => m.Y0); mai.YMax = mai.Mat.Max(m => m.Y1);

            DungMangXoi(mai, mxB, mxG, seno, thapDau);
            DungCuaTroiMai(mai, km, doc, ngang);
            DungTamLaySang(mai, km, ngang);
            DungLopCauTao(mai);
            DungCaoDo(mai, seno);
            KiemTraCauTruc(mai, doc);
        }

        /// <summary>Tường chắn mái: đỉnh vừa che kín tôn ở nóc (bản mẫu: ngang đỉnh kèo ở nóc), trụ thép đứng trên đầu kèo sau tấm tường.</summary>
        private void DungChanMai(MoHinhMai mai, MaiKhaiBaoKt km)
        {
            var q = _q.Mai.ChanMai;
            const string p = "kienTruc.mai.caoTuongChanMai";
            double H = mai.CaoDoDinhCot, i = mai.DoDoc / 100;
            var doc = _l.TrucDocChinh.ToList(); var ngang = _l.TrucNgangChinh.ToList();
            double nhipMax = doc.Zip(doc.Skip(1), (a, b) => b.ToaDo - a.ToaDo).DefaultIfEmpty(B).Max();
            double noc = i * (mai.Dang switch { DangMai.HaiMaiDoc => B / 2, DangMai.MotMaiDoc => B, DangMai.NhieuNhipMangXoiGiua => nhipMax / 2, _ => nhipMax });
            noc += mai.DayMaiDung;
            double cao = Math.Min(q.CaoToiDa, Math.Max(q.CaoToiThieu, Math.Ceiling(noc / 100 - 1e-6) * 100));
            if (km.CaoTuongChanMai is double c)
            {
                if (c < 600 || c > 6000) _tb.Loi(p, "Chiều cao tường chắn mái (tính từ đỉnh cột) phải trong khoảng 600 – 6000 mm; để trống thì phần mềm tự tính.");
                else cao = c;
            }
            else if (noc > q.CaoToiDa + 1)
                _tb.ThongTin(p, $"Nóc mái cao hơn đỉnh cột {So(noc)} mm: tường chắn mái tự lấy tới {So(q.CaoToiDa)} mm nên phần mái gần nóc còn nhìn thấy. Muốn che hết thì nhập chiều cao.");
            if (mai.DiemMai == KieuDiemMai.Seno) { mai.DiemMai = KieuDiemMai.VuonMai; _tb.ThongTin("kienTruc.mai.diemMai", "Đã có tường chắn mái nên không dựng thêm tường sênô xây."); }
            var tam = _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.LoaiTam != LoaiTamBaoChe.Khong).GroupBy(w => (w.LoaiTam, w.DayTam)).OrderByDescending(g => g.Sum(w => w.ChieuDai)).FirstOrDefault()?.Key ?? (q.Tam, q.DayTam);
            // Tường xây hết chiều cao: phần cao hơn đỉnh cột vẫn là tấm trên khung thép.
            foreach (var w in _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.CaoXay > 0 && w.PhanTren == LoaiTamBaoChe.Khong))
            { w.PhanTren = w.LoaiTam = tam.Item1; w.DayPhanTren = w.DayTam = tam.Item2; w.CaoXay = Math.Min(w.CaoXay, H); }
            double buoc = ngang.Zip(ngang.Skip(1), (a, b) => b.ToaDo - a.ToaDo).DefaultIfEmpty(6000).Max();
            var cm = new TuongChanMaiDinhVi { Cao = cao, ZDinh = H + cao, LoaiTam = tam.Item1, DayTam = tam.Item2, Tru = ThepTruChanMai.Chon(_ct.ThongTin?.DiaDiem, buoc / 1000, (H + cao) / 1000, cao / 1000) };
            cm.XaGoThep = ThepTruChanMai.ChonXaGo(_ct.ThongTin?.DiaDiem, buoc / 1000, cm.ZDinh / 1000);
            if (_ct.KetCau?.TuChon?.ChanMai is { } tcm)
            {
                cm.Tru = ThepTruChanMai.Bang.FirstOrDefault(t => t.Ten == tcm.Tru) ?? cm.Tru;
                cm.BuocHangXaGo = tcm.BuocXaGo ?? cm.BuocHangXaGo;
            }
            // Bản đế nằm trọn trên đầu kèo (mặt ngoài cột biên), xà gồ nằm giữa tấm tường và trụ.
            cm.TruTu = Math.Max(bc + TuongChanMaiDinhVi.NhoBanDe, cm.LungTam + cm.XaGoThep.H + 5);
            cm.MangTu = Math.Ceiling(cm.TruDen + 15);
            mai.ChanMai = cm;
        }

        private static string TenLoaiTon(LoaiTonMai l) => l switch
        {
            LoaiTonMai.SongVuong => "sóng vuông", LoaiTonMai.SongTron => "sóng tròn", LoaiTonMai.KlipLok => "kẹp (klip-lok)", _ => "khoá (seam-lock)",
        };

        private MangXoiKhaiBao MangXoiCauHinh(MangXoiKhaiBao? nhap, MangXoiKhaiBao md, string p)
        {
            var m = new MangXoiKhaiBao
            {
                Rong = nhap?.Rong ?? md.Rong ?? 330, Sau = nhap?.Sau ?? md.Sau ?? 345,
                DoDoc = nhap?.DoDoc ?? md.DoDoc ?? 0.5, VatLieu = nhap?.VatLieu ?? md.VatLieu ?? "",
            };
            if (m.Rong <= 0) { _tb.Loi(p + ".rong", "Bề rộng máng xối phải lớn hơn 0."); m.Rong = md.Rong ?? 330; }
            if (m.Sau <= 0) { _tb.Loi(p + ".sau", "Chiều sâu máng xối phải lớn hơn 0."); m.Sau = md.Sau ?? 345; }
            if (m.DoDoc <= 0 || m.DoDoc > 5) { _tb.Loi(p + ".doDoc", "Độ dốc đáy máng phải trong khoảng 0 – 5 %."); m.DoDoc = md.DoDoc ?? 0.5; }
            return m;
        }

        // ───────────────────────────── kết cấu sơ bộ ─────────────────────────────

        private KetCauSoBo TinhKetCau()
        {
            var k = _ct.KhoiNha;
            var t = _q.TietDienSoBo;
            bool thep = k.LoaiKhung == LoaiKhung.ThepTienChe;
            double nhipMax = k.Nhip.DefaultIfEmpty(B).Max();
            var kc = new KetCauSoBo { LaThep = thep, XaGoCao = _ct.KetCau?.XaGoMai?.H ?? _q.Mai.XaGoCao };
            var keo = _ct.CauKien?.Keo?.FirstOrDefault(x => x.TietDien != null && x.TietDien.H > 0);
            bool keoTuThietKe = !thep && _ct.KetCau?.DaThietKe is { Btct: true, KeoNguoiDung: false };
            if (_ct.KetCau?.Keo is { H: > 0 } kk)
            {
                kc.KeoH = kk.H; kc.KeoB = kk.B > 0 ? kk.B : (thep ? t.KeoThepB : t.KeoBtctB);
                bool daTinh = _ct.KetCau.DaThietKe != null && (thep ? _ct.KetCau.DaThietKe.Thep : _ct.KetCau.DaThietKe.Btct);
                kc.NguonKeo = daTinh ? $"tiết diện đã tính (h = {kk.H:0}, thuyết minh kết cấu)" : $"người dùng nhập (ketCau.keo h = {kk.H:0})";
            }
            else if (keo != null)
            {
                kc.KeoH = keo.TietDien!.H; kc.KeoB = keo.TietDien.B > 0 ? keo.TietDien.B : (thep ? t.KeoThepB : t.KeoBtctB);
                kc.NguonKeo = $"người dùng nhập ({(string.IsNullOrEmpty(keo.TietDien.Ten) ? $"h = {kc.KeoH:0}" : keo.TietDien.Ten)})";
            }
            else if (thep)
            {
                kc.KeoH = Math.Max(t.KeoThepMin, Math.Ceiling(nhipMax / t.KeoThepTyLe / 50) * 50); kc.KeoB = t.KeoThepB;
                kc.NguonKeo = $"sơ bộ h = L/{So(t.KeoThepTyLe)} = {kc.KeoH:0} mm";
            }
            else
            {
                kc.KeoH = Math.Max(t.KeoBtctMin, Math.Ceiling(nhipMax / t.KeoBtctTyLe / 50) * 50); kc.KeoB = t.KeoBtctB;
                kc.NguonKeo = $"sơ bộ h = L/{So(t.KeoBtctTyLe)} = {kc.KeoH:0} mm";
            }
            // Cột bê tông: kèo thép theo mẫu xưởng, trừ khi người dùng tự nhập tiết diện kèo / dầm mái. Tiết diện do bước thiết kế kết cấu ghi vào
            // không tính là người dùng nhập, để bản vẽ kiến trúc giống nhau dù có hay không chọn bộ kết cấu.
            kc.KeoThep = thep || !_ct.LaNhaVanPhong && t.KeoThepTrenCotBtct && (keoTuThietKe || _ct.KetCau?.Keo is not { H: > 0 }) && keo == null;
            if (thep)
            {
                kc.NachH = _ct.KetCau?.Nach is { H: > 0 } kn ? kn.H : Math.Ceiling(kc.KeoH * t.NachTyLe / 50) * 50;
                kc.NachDai = Math.Round(nhipMax * t.NachDaiTyLeNhip / 100) * 100;
            }
            foreach (LoaiCot lc in Enum.GetValues(typeof(LoaiCot)))
            {
                var s = _qt.LayKichThuocCot(_ct, lc);
                kc.Cot[lc] = (s.B, s.H);
            }
            bool cotKc = QuyTacThietKe.CotTheoKetCau(_ct, LoaiCot.Bien) || QuyTacThietKe.CotTheoKetCau(_ct, LoaiCot.Giua);
            bool daTinhCot = _ct.KetCau?.DaThietKe != null && (thep ? _ct.KetCau.DaThietKe.Thep : _ct.KetCau.DaThietKe.Btct);
            kc.NguonCot = cotKc ? (daTinhCot ? "tiết diện đã tính, thuyết minh kết cấu" : "người dùng nhập ketCau.cot…")
                : _ct.CauKien?.Cot?.Any(c => c.TietDien != null) == true ? "người dùng nhập" : "ký hiệu cột sơ bộ (cấu hình tietDienCotKyHieu)";
            return kc;
        }

        // ───────────────────────────── máng xối, ống thoát nước ─────────────────────────────

        private void DungMangXoi(MoHinhMai mai, MangXoiKhaiBao mxB, MangXoiKhaiBao mxG, bool seno, bool thapDau)
        {
            var doc = _l.TrucDocChinh.ToList();
            var ngang = _l.TrucNgangChinh.ToList();
            var ong = _kt.OngThoatNuoc;
            var qo = _q.MangXoi.Ong;
            double D = ong?.DuongKinh ?? (mai.ChanMai != null ? _q.Mai.ChanMai.OngDuongKinh : qo.DuongKinh) ?? 114, aMax = ong?.DienTichToiDa ?? qo.DienTichToiDa ?? 200, sMax = ong?.KhoangCachToiDa ?? qo.KhoangCachToiDa ?? 24000;
            string vlOng = ong?.VatLieu ?? qo.VatLieu ?? "";
            if (D <= 0) { _tb.Loi("kienTruc.ongThoatNuoc.duongKinh", "Đường kính ống phải lớn hơn 0."); D = 114; }
            if (aMax <= 0) { _tb.Loi("kienTruc.ongThoatNuoc.dienTichToiDa", "Diện tích mái một ống phục vụ phải lớn hơn 0 (m²)."); aMax = 200; }
            if (sMax < 3000) { _tb.Loi("kienTruc.ongThoatNuoc.khoangCachToiDa", "Khoảng cách ống tối đa phải từ 3000 mm trở lên."); sMax = 24000; }

            // Máng tại mọi mép thấp của mặt mái: mép ngoài cùng là máng biên, mép trong là máng giữa.
            var tim = new List<(double Y, bool Giua, string Truc)>();
            foreach (var m in mai.Mat)
            {
                double yThap = m.ThapOY0 ? m.Y0 : m.Y1;
                bool bien = yThap <= mai.YMin + 1 || yThap >= mai.YMax - 1;
                if (bien)
                {
                    bool dauA = yThap <= mai.YMin + 1;
                    double yc = mai.ChanMai is { } cm ? (dauA ? -bc + cm.MangTu + mxB.Rong!.Value / 2 : B + bc - cm.MangTu - mxB.Rong!.Value / 2)
                                     : seno ? (dauA ? -bc + mai.DaySeno + mxB.Rong!.Value / 2 : B + bc - mai.DaySeno - mxB.Rong!.Value / 2)
                                     // Máng treo ngoài tường: thành trong không lấn vào mặt ngoài tường bao, mép tôn nhỏ vào lòng máng.
                                     : (dauA ? Math.Min(yThap, -bc - mxB.Rong!.Value) + mxB.Rong!.Value / 2 : Math.Max(yThap, B + bc + mxB.Rong!.Value) - mxB.Rong!.Value / 2);
                    tim.Add((yc, false, dauA ? doc[0].Ten : doc[doc.Count - 1].Ten));
                }
                else
                {
                    var truc = doc.OrderBy(t => Math.Abs(t.ToaDo - yThap)).First();
                    double yc = truc.ToaDo;
                    if (mai.Dang == DangMai.RangCua) yc += (thapDau ? 1 : -1) * mxG.Rong!.Value / 2;
                    tim.Add((yc, true, truc.Ten));
                }
            }
            tim = tim.GroupBy(t => Math.Round(t.Y)).Select(g => g.First()).OrderBy(t => t.Y).ToList();
            int so = 0, soOng = 0;
            foreach (var (yc, giua, truc) in tim)
            {
                var cfg = giua ? mxG : mxB;
                var mx = new MangXoiDinhVi
                {
                    Ma = $"MX{++so}", Giua = giua, Y = yc, Truc = truc, Rong = cfg.Rong!.Value, Sau = cfg.Sau!.Value, DoDoc = cfg.DoDoc!.Value, VatLieu = cfg.VatLieu ?? "",
                    X0 = giua ? -bc : mai.XMin, X1 = giua ? L + bc : mai.XMax,
                };
                double yMieng = giua ? truc == "" ? yc : doc.First(t => t.Ten == truc).ToaDo : yc;
                mx.CaoDoMieng = Math.Round(mai.Zs(giua ? yMieng : (yc < B / 2 ? mai.YMin : mai.YMax)) - 20);
                if (!giua && mai.ChanMai is { } cmx)
                {
                    // Đáy máng nằm trên cánh kèo và trên đầu bu lông chân trụ; thành phía mái nằm dưới mặt dưới tôn.
                    double s = yc < B / 2 ? 1 : -1, goc = yc < B / 2 ? -bc : B + bc;
                    double day = Math.Ceiling(Math.Max(mai.Zt(goc + s * cmx.MangDen) + 5, mai.Zt(goc + s * cmx.TruDen) + cmx.Tru.DayBanDe + 45));
                    double sauMax = Math.Floor((mai.Zs(goc + s * cmx.MepTon) - mai.DaySongTon / mai.CosAlpha - 5 - day) / 5) * 5;
                    if (_kt.MangXoi?.Sau is double sn && sn > sauMax + 0.5)
                        _tb.CanhBao("kienTruc.mangXoi.sau", $"Thành máng phía mái cao {So(sn)} mm vướng mặt dưới tôn mái: giảm còn {So(Math.Max(60, sauMax))} mm (muốn sâu hơn thì dùng xà gồ mái cao hơn).");
                    mx.Sau = Math.Max(60, Math.Min(mx.Sau, sauMax));
                    mx.SauTuong = Math.Min(mx.Sau + _q.Mai.ChanMai.MangThemThanhTuong, cmx.ZDinh - day - 100);
                    mx.CaoDoMieng = day + mx.Sau;
                }
                // Diện tích thu: các mặt mái có mép thấp gần máng nhất.
                foreach (var m in mai.Mat)
                {
                    double yThap = m.ThapOY0 ? m.Y0 : m.Y1;
                    var gan = tim.OrderBy(t => Math.Abs(t.Y - yThap)).First();
                    if (Math.Abs(gan.Y - yc) < 1) { var (ta, tb) = mai.DoanTon(m); mx.DienTichThu += (tb - ta) * (mai.XMax - mai.XMin) / 1e6; }
                }
                double dai = mx.X1 - mx.X0;
                int nA = (int)Math.Ceiling(mx.DienTichThu / aMax - 1e-9), nS = (int)Math.Ceiling(dai / sMax - 1e-9);
                int n = Math.Max(1, Math.Max(nA, nS));
                n = Math.Min(n, Math.Max(1, ngang.Count));
                // Đặt tại trục ngang (ống bám cột) gần vị trí chia đều nhất.
                var dung = new HashSet<string>();
                var xs = new List<(double X, string Truc)>();
                for (int t = 0; t < n; t++)
                {
                    double muc = mx.X0 + dai * (2 * t + 1) / (2 * n);
                    var tr = ngang.Where(a => !dung.Contains(a.Ten)).OrderBy(a => Math.Abs(a.ToaDo - muc)).FirstOrDefault();
                    if (tr == null) { xs.Add((muc, "")); continue; }
                    dung.Add(tr.Ten); xs.Add((tr.ToaDo, tr.Ten));
                }
                xs = xs.OrderBy(x => x.X).ToList();
                double nuaCot = _qt.LayKichThuocCot(_ct, LoaiCot.Giua).B / 2;
                foreach (var (x, tr) in xs)
                {
                    double ox = x, oy;
                    bool trong = giua || seno;
                    if (giua) { int h = x >= L - 1 ? -1 : 1; ox = x + h * (nuaCot + D / 2 + 30); oy = yc; }
                    else if (seno) oy = yc;
                    else oy = yc < B / 2 ? -bc - D / 2 - 30 : B + bc + D / 2 + 30;
                    bool hop = !giua && mai.ChanMai != null;
                    // Mặt tiền full kính: ống đi trong nhà, cạnh cột và phía trong dầm biên, không chạy trước vách kính.
                    if (hop && FullKinh && _kq.VungVanPhong is not { NgoaiXuong: true } && HuongMatTien.Ra(_kq, 0, 0, L, B).Y * (yc < B / 2 ? -1 : 1) > 0.5)
                    {
                        hop = false; trong = true; double lech = Math.Max(nuaCot, 200) + D / 2 + 30;
                        ox = x + (x >= L - 1 ? -1 : 1) * (nuaCot + D / 2 + 30); oy = yc < B / 2 ? lech : B - lech;
                    }
                    if (hop) oy = yc < B / 2 ? -bc - TuongChanMaiDinhVi.HopCachTuong - TuongChanMaiDinhVi.HopRong / 2 : B + bc + TuongChanMaiDinhVi.HopCachTuong + TuongChanMaiDinhVi.HopRong / 2;
                    mx.Ong.Add(new OngThoatNuocDinhVi { Ma = $"OT{++soOng}", X = ox, Y = oy, DuongKinh = D, VatLieu = vlOng, TrucNgang = tr, TrongNha = trong, Mang = mx,
                        HopThu = hop ? (mx.CaoDoDay - TuongChanMaiDinhVi.HopDuoiMang, Math.Min(mx.CaoDoDay - TuongChanMaiDinhVi.HopDuoiMang + TuongChanMaiDinhVi.HopCao, mai.ChanMai!.ZDinh - 200)) : null });
                }
                // Điểm phân thuỷ: đầu máng (nếu xa ống) và giữa hai ống liền nhau.
                var px = mx.Ong.Select(o => o.X).OrderBy(x => x).ToList();
                if (px[0] - mx.X0 > 500) mx.DiemCao.Add(mx.X0);
                for (int t = 0; t + 1 < px.Count; t++) mx.DiemCao.Add((px[t] + px[t + 1]) / 2);
                if (mx.X1 - px[px.Count - 1] > 500) mx.DiemCao.Add(mx.X1);
                double dongMax = 0;
                foreach (var d in mx.DiemCao) dongMax = Math.Max(dongMax, px.Min(x => Math.Abs(x - d)));
                mx.CanCu = $"Diện tích thu {So(mx.DienTichThu, "0")} m² ÷ {So(aMax, "0")} m²/ống → {nA}; dài {DinhDang.Met(dai)} ÷ {DinhDang.Met(sMax)} → {nS}; chọn {mx.Ong.Count} ống {vlOng} D{D:0}, dòng chảy dài nhất {DinhDang.Met(dongMax)}";
                mai.MangXoi.Add(mx);
            }
            if (tim.Count == 0) _tb.CanhBao("kienTruc.mai", "Mái không có mép thấp nào để đặt máng xối.");
            _tb.ThongTin("kienTruc.ongThoatNuoc", $"Tự bố trí {mai.MangXoi.Sum(m => m.Ong.Count)} ống thoát nước mưa trên {mai.MangXoi.Count} máng: mỗi ống ≤ {So(aMax, "0")} m² mái, hai ống cách nhau ≤ {DinhDang.Met(sMax)}{(ong?.DienTichToiDa != null || ong?.KhoangCachToiDa != null ? " (theo khai báo kienTruc.ongThoatNuoc)" : _q.MangXoi.Nguon != "" ? " (căn cứ mặc định: " + _q.MangXoi.Nguon + ")" : "")}.");
        }

        // ───────────────────────────── cửa trời, tấm lấy sáng ─────────────────────────────

        private (double X0, double X1)? DoanTrucNgang(string? tu, string? den, string p)
        {
            double x0 = 0, x1 = L;
            if (tu != null)
            {
                var t = _l.TrucNgang.FirstOrDefault(a => a.Ten == tu);
                if (t == null) { _tb.Loi(p + ".tuTruc", $"Không có trục ngang '{tu}'. Các trục: {string.Join(", ", _l.TrucNgang.Select(a => a.Ten))}."); return null; }
                x0 = t.ToaDo;
            }
            if (den != null)
            {
                var t = _l.TrucNgang.FirstOrDefault(a => a.Ten == den);
                if (t == null) { _tb.Loi(p + ".denTruc", $"Không có trục ngang '{den}'. Các trục: {string.Join(", ", _l.TrucNgang.Select(a => a.Ten))}."); return null; }
                x1 = t.ToaDo;
            }
            if (x1 <= x0 + 1) { _tb.Loi(p + ".denTruc", "Trục kết thúc phải nằm sau trục bắt đầu."); return null; }
            return (x0, x1);
        }

        private void DungCuaTroiMai(MoHinhMai mai, MaiKhaiBaoKt km, List<Truc> doc, List<Truc> ngang)
        {
            if (!_ct.KhoiNha.CuaTroi && km.CuaTroi == null) return;
            const string p = "kienTruc.mai.cuaTroi";
            var ct = km.CuaTroi ?? new CuaTroiKhaiBao();
            bool nocGio = ct.Loai == LoaiThongGioMai.NocGio;
            string ten = CuaTroiDinhVi.TenLoai(ct.Loai);
            var md = nocGio ? _q.Mai.NocGio : ct.Loai == LoaiThongGioMai.ThongGioNoc ? _q.Mai.ThongGioNoc : _q.Mai.CuaTroi;
            double rong = ct.Rong ?? md.Rong;
            double cao = ct.Cao ?? md.Cao;
            if (rong <= 0) { _tb.Loi(p + ".rong", "Bề rộng cửa trời phải lớn hơn 0."); return; }
            if (cao <= 0) { _tb.Loi(p + ".cao", "Chiều cao cửa trời phải lớn hơn 0."); return; }
            if (nocGio && rong < HinhNocGio.RongMin) { _tb.Loi(p + ".rong", $"Họng nóc gió rộng {DinhDang.Mm(rong)} quá hẹp: tối thiểu {DinhDang.Mm(HinhNocGio.RongMin)}."); return; }
            if (nocGio && cao < HinhNocGio.CaoMin) { _tb.Loi(p + ".cao", $"Nóc gió cao {DinhDang.Mm(cao)} quá thấp: tối thiểu {DinhDang.Mm(HinhNocGio.CaoMin)} để hai lớp diềm so le còn khe thoát gió."); return; }
            if (mai.Noc.Count == 0)
            {
                _tb.CanhBao(km.CuaTroi != null ? p : "khoiNha.cuaTroi", $"Mái {(mai.Dang == DangMai.MotMaiDoc ? "một dốc" : "răng cưa")} không có nóc để đặt {ten.ToLowerInvariant()}: bỏ qua (mái răng cưa đã lấy sáng, thông gió qua mặt đứng của răng).");
                return;
            }
            var doan = DoanTrucNgang(ct.TuTruc, ct.DenTruc, p);
            if (doan == null) return;
            if (nocGio)
            {
                double cach = ct.CachDauHoi ?? _q.Mai.NocGioCachDauHoi;
                if (cach < 0) { _tb.Loi(p + ".cachDauHoi", "Khoảng cách từ đầu hồi đến nóc gió không được âm."); return; }
                double x0 = doan.Value.X0 + (ct.TuTruc == null ? cach : 0), x1 = doan.Value.X1 - (ct.DenTruc == null ? cach : 0);
                if (x1 - x0 < HinhNocGio.DaiMin) _tb.CanhBao(p + ".cachDauHoi", $"Nhà ngắn: lùi {DinhDang.Mm(cach)} mỗi đầu thì nóc gió còn dưới {DinhDang.Mm(HinhNocGio.DaiMin)}, giữ nóc gió chạy hết chiều dài.");
                else doan = (x0, x1);
            }
            double i = mai.DoDoc / 100;
            foreach (var yr in mai.Noc)
            {
                var mt = mai.Mat.Where(m => m.Chua(yr)).Min(m => m.Rong);
                if (rong > 0.6 * mt) { _tb.Loi(p + ".rong", $"{ten} rộng {DinhDang.Mm(rong)} quá lớn so với mặt mái ({DinhDang.Met(mt)})."); return; }
                double zChan = mai.Zs(yr - rong / 2);
                var c = new CuaTroiDinhVi
                {
                    Loai = ct.Loai, YTim = yr, Rong = rong, Cao = cao, X0 = doan.Value.X0, X1 = doan.Value.X1,
                    ZChan = zChan, ZDiem = zChan + cao, Vuon = nocGio ? Math.Max(HinhNocGio.VuonMin, _q.Mai.NocGioVuon) : ct.Loai == LoaiThongGioMai.ThongGioNoc ? 150 : 300,
                };
                c.ZDinh = c.ZDiem + i * rong / 2;
                if (nocGio) (c.Thep, c.DayXaGo, c.CanhXaGo) = ThepNocGio.Chon(_ct.ThongTin?.DiaDiem, ngang.Zip(ngang.Skip(1), (a, b) => b.ToaDo - a.ToaDo).DefaultIfEmpty(6000).Max(), c.ZDinh, cao);
                if (nocGio) c = c.VoiCo(_ct.KetCau?.TuChon?.NocGio);
                mai.CuaTroi.Add(c);
            }
        }

        private void DungTamLaySang(MoHinhMai mai, MaiKhaiBaoKt km, List<Truc> ngang)
        {
            var ts = km.TamLaySang;
            var q = _q.Mai.TamLaySang;
            double tyLe = ts?.TyLe ?? q.TyLe, w = ts?.Rong ?? q.Rong;
            mai.VatLieuTamLaySang = ts?.VatLieu ?? q.VatLieu;
            const string p = "kienTruc.mai.tamLaySang";
            if (tyLe < 0 || tyLe > 30) { _tb.Loi(p + ".tyLe", "Tỷ lệ tấm lấy sáng phải trong khoảng 0 – 30 %."); return; }
            if (w <= 0) { _tb.Loi(p + ".rong", "Bề rộng tấm lấy sáng phải lớn hơn 0."); return; }
            // Dải đặt tấm trên mỗi mặt: lùi khỏi mép mái và nóc (và cửa trời).
            var dai = new List<(double A, double B)>();
            foreach (var m in mai.Mat)
            {
                bool thap0 = m.ThapOY0;
                var (tonA, tonB) = mai.DoanTon(m);
                double a = tonA + (thap0 ? q.LuiDiem : q.LuiNoc), b = tonB - (thap0 ? q.LuiNoc : q.LuiDiem);
                foreach (var c in mai.CuaTroi)
                {
                    if (Math.Abs(c.YTim - m.Y0) < 1) a = Math.Max(a, m.Y0 + c.Rong / 2 + c.Vuon + 300);
                    if (Math.Abs(c.YTim - m.Y1) < 1) b = Math.Min(b, m.Y1 - c.Rong / 2 - c.Vuon - 300);
                }
                if (b - a >= 1000) dai.Add((a, b));
            }
            var o = Enumerable.Range(0, ngang.Count - 1).Select(t => (ngang[t].ToaDo, ngang[t + 1].ToaDo)).ToList();
            void Dat(int mat, (double A, double B) oBuoc, int soTam)
            {
                var (ya, yb) = dai[mat];
                double buoc = oBuoc.B - oBuoc.A;
                for (int t = 0; t < soTam; t++)
                {
                    double xc = oBuoc.A + buoc * (t + 1) / (soTam + 1);
                    mai.TamLaySang.Add(new TamLaySangDinhVi { X0 = xc - w / 2, X1 = xc + w / 2, Y0 = ya, Y1 = yb });
                }
            }
            if (ts?.ViTri is { Count: > 0 } vt)
            {
                int soTam = ts.SoTamMoiO ?? 1;
                if (soTam < 1) { _tb.Loi(p + ".soTamMoiO", "Số tấm mỗi ô phải từ 1."); return; }
                for (int t = 0; t < vt.Count; t++)
                {
                    var d = DoanTrucNgang(vt[t].TuTruc, vt[t].DenTruc, $"{p}.viTri[{t}]");
                    if (d == null) continue;
                    foreach (var ob in o.Where(x => x.Item1 >= d.Value.X0 - 1 && x.Item2 <= d.Value.X1 + 1))
                    {
                        if (soTam * w > ob.Item2 - ob.Item1 - 600) { _tb.CanhBao($"{p}.soTamMoiO", $"{soTam} tấm rộng {DinhDang.Mm(w)} không vừa ô bước cột {DinhDang.Met(ob.Item2 - ob.Item1)}."); continue; }
                        for (int m = 0; m < dai.Count; m++) Dat(m, ob, soTam);
                    }
                }
            }
            else if (tyLe > 0 && dai.Count > 0)
            {
                double can = tyLe / 100 * mai.DienTichMai;
                double tb1 = dai.Average(d => d.B - d.A) * w / 1e6;
                int N = (int)Math.Ceiling(can / tb1 - 1e-9);
                var oDung = o.Count > 2 ? o.Skip(1).Take(o.Count - 2).ToList() : o;
                int slot = dai.Count * oDung.Count;
                if (N <= slot)
                {
                    int moiMat = (int)Math.Ceiling(N / (double)dai.Count);
                    for (int m = 0; m < dai.Count; m++)
                        for (int t = 0; t < moiMat; t++)
                        {
                            int idx = (int)Math.Floor((t + 0.5) * oDung.Count / moiMat);
                            Dat(m, oDung[Math.Min(idx, oDung.Count - 1)], 1);
                        }
                }
                else
                {
                    int kq = (int)Math.Ceiling(N / (double)slot);
                    double rongO = oDung.Min(x => x.Item2 - x.Item1);
                    if (kq * w > rongO - 600) { kq = Math.Max(1, (int)Math.Floor((rongO - 600) / w)); _tb.CanhBao(p + ".tyLe", $"Tỷ lệ {So(tyLe)}% cần quá nhiều tấm trong mỗi ô bước cột; chỉ đặt được {kq} tấm/ô."); }
                    for (int m = 0; m < dai.Count; m++) foreach (var ob in oDung) Dat(m, ob, kq);
                }
            }
            else if (tyLe > 0) _tb.CanhBao(p, "Mặt mái quá hẹp để đặt tấm lấy sáng (sau khi lùi khỏi mép mái, nóc và cửa trời).");
            mai.TyLeLaySangThucTe = mai.DienTichMai > 0 ? 100 * mai.TamLaySang.Sum(t => t.DienTich) / mai.DienTichMai : 0;
            if (mai.TamLaySang.Count > 0)
                _tb.ThongTin(p, $"Bố trí {mai.TamLaySang.Count} tấm lấy sáng {DinhDang.Mm(w)} = {So(mai.TamLaySang.Sum(t => t.DienTich), "0.#")} m², đạt {So(mai.TyLeLaySangThucTe, "0.0")}% diện tích mái{(tyLe > 0 && ts?.ViTri == null ? $" (yêu cầu {So(tyLe)}%)" : "")}.");
        }

        // ───────────────────────────── cấu tạo, cao độ ─────────────────────────────

        private void DungLopCauTao(MoHinhMai mai)
        {
            var c = _q.CauTao;
            mai.LopMai.Add(c.MaiTon.Replace("{loai}", TenLoaiTon(mai.LoaiTon)).Replace("{day}", So(mai.DayTon)).Replace("{mau}", mai.MauTon));
            if (mai.CachNhiet.Loai != LoaiCachNhiet.Khong)
            {
                var mau = c.CachNhiet.TryGetValue(mai.CachNhiet.Loai.ToString(), out var s) ? s : "Lớp cách nhiệt dày {day} mm";
                mai.LopMai.Add(mau.Replace("{day}", So(mai.CachNhiet.Day)));
            }
            if (mai.Luoi) mai.LopMai.Add(c.Luoi);
            mai.LopMai.Add(MoTaXaGo());
            var kc = mai.KetCau;
            mai.LopMai.Add(kc.LaThep ? $"Kèo thép tổ hợp I{kc.KeoH:0}x{kc.KeoB:0} ({kc.NguonKeo})" : kc.KeoThep ? "Vì kèo thép tổ hợp tiết diện thay đổi trên cột BTCT (xem bản vẽ kết cấu)" : $"Dầm mái BTCT {kc.KeoB:0}x{kc.KeoH:0} ({kc.NguonKeo})");
            mai.LopNen = (_kt.CauTaoNen is { Count: > 0 } n ? n : _ct.LaNhaVanPhong ? c.NenVanPhong : c.Nen).ToList();
            mai.DayNen = c.DayNen;
        }

        /// <summary>Mô tả xà gồ trong cấu tạo mái: theo tiết diện đã khai hoặc đã thiết kế, chưa có thì theo quy tắc.</summary>
        private string MoTaXaGo()
        {
            if (_ct.KetCau?.XaGoMai is not { H: { } h } x) return _q.Mai.XaGoMoTa;
            var md = new QuyTacXaGo();
            var td = TietDienKc.ThepHinhMong((x.Loai ?? md.MaiLoai) == LoaiXaGo.Z ? DangTietDien.Z : DangTietDien.C, h, x.B ?? md.MaiB, x.C ?? md.MaiC, x.T ?? md.MaiT);
            return $"Xà gồ {td.Ten} mạ kẽm, a = {x.KhoangCach ?? 1200:0}";
        }

        private void DungCaoDo(MoHinhMai mai, bool seno)
        {
            var k = _ct.KhoiNha;
            var ds = mai.CaoDo;
            ds.Add(new CaoDoMoc(TenCaoDo.San, _kt.Nen?.CotNgoaiNha ?? _q.NenNgoaiNha.CotNgoaiNha));
            ds.Add(new CaoDoMoc(TenCaoDo.Nen, 0));
            double xay = _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.TangDen == 1).Select(w => w.CaoXay).DefaultIfEmpty(0).Max();
            if (xay > 0) ds.Add(new CaoDoMoc(TenCaoDo.DinhTuongXay, xay));
            if (_ct.CauTruc.Count > 0)
            {
                var c = _ct.CauTruc.OrderByDescending(x => x.CaoDoDinhRay).First();
                ds.Add(new CaoDoMoc(TenCaoDo.VaiCot, c.CaoDoDinhRay - _q.CauTruc.ChieuCaoRay - (c.DamCauTruc?.ChieuCao ?? 500)));
                ds.Add(new CaoDoMoc(TenCaoDo.DinhRay, c.CaoDoDinhRay));
            }
            ds.Add(new CaoDoMoc(TenCaoDo.DinhCot, k.CaoDoDinhCot));
            double ztMax = mai.Mat.Max(m => Math.Max(m.Zt0, m.Zt1));
            if (mai.Dang is DangMai.MotMaiDoc or DangMai.RangCua)
            {
                double Kep(double y) => Math.Max(0, Math.Min(B, y));
                double cotCao = mai.Mat.Max(m => Math.Max(m.Zt(Kep(m.Y0)), m.Zt(Kep(m.Y1))));
                ds.Add(new CaoDoMoc(TenCaoDo.DinhCotCao, Math.Round(cotCao)));
            }
            ds.Add(new CaoDoMoc(TenCaoDo.DinhMai, Math.Round(mai.DinhMai)));
            if (mai.CuaTroi.Count > 0) ds.Add(new CaoDoMoc(TenCaoDo.DinhThongGio(mai), Math.Round(mai.CuaTroi.Max(c => c.ZDinh))));
            if (mai.ChanMai is { } cm) ds.Add(new CaoDoMoc(TenCaoDo.DinhChanMai, Math.Round(cm.ZDinh)));
            if (seno) ds.Add(new CaoDoMoc(TenCaoDo.DinhSeno, Math.Round(mai.Zs(mai.YMin) + mai.CaoSeno)));
            _tb.ThongTin("kienTruc.mai", $"Mái {TenDang(mai.Dang)}, i = {So(mai.DoDoc)}%: " + string.Join("; ", ds.Select(d => $"{d.Ten.ToLowerInvariant()} {Cot3(d.CaoDo)}")) + ".");
        }

        public static string TenDang(DangMai d) => d switch
        {
            DangMai.HaiMaiDoc => "hai mái dốc", DangMai.MotMaiDoc => "một mái dốc", DangMai.NhieuNhipMangXoiGiua => "nhiều nhịp, máng xối giữa", _ => "răng cưa",
        };

        /// <summary>Mặt trong các cột khung của một nhịp (để tính nách khung), theo hướng vào trong nhịp.</summary>
        public static List<(double YMat, int Huong)> MatCotNhip(MoHinhMai mai, LuoiTruc l, int nhip)
        {
            var doc = l.TrucDocChinh.ToList();
            var kc = mai.KetCau;
            double hB = kc.Cot[LoaiCot.Bien].H, hG = kc.Cot[LoaiCot.Giua].H;
            var kq = new List<(double, int)>();
            for (int j = 0; j < doc.Count; j++)
            {
                bool bien = j == 0 || j == doc.Count - 1;
                double y = doc[j].ToaDo;
                if (j == 0) kq.Add((y + hB, 1));
                else if (j == doc.Count - 1) kq.Add((y - hB, -1));
                else { kq.Add((y + hG / 2, 1)); kq.Add((y - hG / 2, -1)); }
            }
            return kq;
        }

        private void KiemTraCauTruc(MoHinhMai mai, List<Truc> doc)
        {
            var qc = _q.CauTruc;
            var mat = MatCotNhip(mai, _l, 0);
            for (int n = 0; n < _ct.CauTruc.Count; n++)
            {
                var c = _ct.CauTruc[n];
                string p = $"cauTruc[{n}]";
                if (c.Nhip < 1 || c.Nhip >= doc.Count) continue;
                var g = qc.Tra(c.SucNang);
                double hk = c.ChieuCaoGabarit ?? g.Hk, b1 = c.B1 ?? g.B1;
                if (hk <= 0) { _tb.Loi(p + ".chieuCaoGabarit", "Chiều cao cầu trục Hk phải lớn hơn 0."); continue; }
                double y0 = doc[c.Nhip - 1].ToaDo, y1 = doc[c.Nhip].ToaDo;
                double r1 = y0 + c.TimRayDenTruc, r2 = y1 - c.TimRayDenTruc;
                // Khe hở ngang: mút cầu trục đến mặt trong cột.
                double matTrai = mat.Where(m => m.Huong == 1 && m.YMat >= y0 - 1 && m.YMat < (y0 + y1) / 2).Select(m => m.YMat).DefaultIfEmpty(y0).Max();
                double matPhai = mat.Where(m => m.Huong == -1 && m.YMat <= y1 + 1 && m.YMat > (y0 + y1) / 2).Select(m => m.YMat).DefaultIfEmpty(y1).Min();
                double hoTrai = r1 - b1 - matTrai, hoPhai = matPhai - (r2 + b1);
                foreach (var (ho, truc) in new[] { (hoTrai, doc[c.Nhip - 1].Ten), (hoPhai, doc[c.Nhip].Ten) })
                    if (ho < qc.KheHoNgangToiThieu)
                        _tb.CanhBao(p + ".timRayDenTruc", $"Khe hở ngang từ mút cầu trục (B1 = {b1:0} mm) đến mặt trong cột trục {truc} chỉ còn {ho:0} mm < {qc.KheHoNgangToiThieu:0} mm: tăng λ hoặc giảm bề rộng cột trên.");
                // Khe hở đứng: đỉnh cầu trục đến mặt dưới kèo / nách khung trên toàn bề rộng cầu trục.
                double dinh = c.CaoDoDinhRay + hk, hoMin = double.MaxValue, yMin = r1;
                for (double y = r1 - b1; y <= r2 + b1 + 1; y += 50)
                {
                    double z = mai.ZDuoiKeo(Math.Min(y, r2 + b1), mat);
                    if (z - dinh < hoMin) { hoMin = z - dinh; yMin = Math.Min(y, r2 + b1); }
                }
                string viTri = $"cách trục {doc[c.Nhip - 1].Ten} {DinhDang.Met(yMin - y0)}";
                mai.KheHoCauTruc.Add(new KheHoCauTrucDinhVi
                {
                    ChiSo = n, Nhip = c.Nhip, SucNang = c.SucNang, Hk = hk, B1 = b1, CaoDoDinhRay = c.CaoDoDinhRay, CaoDoDinhCauTruc = dinh,
                    KheHoDung = hoMin, YKheHoDung = yMin, ViTriKheHoDung = viTri,
                    KheHoNgangTrai = hoTrai, KheHoNgangPhai = hoPhai, TrucTrai = doc[c.Nhip - 1].Ten, TrucPhai = doc[c.Nhip].Ten, YRay1 = r1, YRay2 = r2,
                    Doan = DoanChayCauTruc.Tinh(c, _l, qc),
                });
                if (hoMin < qc.KheHoDinhToiThieu)
                    _tb.CanhBao(p + ".caoDoDinhRay", $"Khe hở từ đỉnh cầu trục {Cot3(dinh)} (ray {Cot3(c.CaoDoDinhRay)} + Hk {hk:0}) đến mặt dưới {(mai.KetCau.NachH > 0 ? "kèo/nách khung" : "kèo")} chỉ còn {hoMin:0} mm tại {viTri} < {qc.KheHoDinhToiThieu:0} mm ({qc.Nguon}). Hạ đỉnh ray, tăng cao độ đỉnh cột hoặc giảm nách khung.");
                else
                    _tb.ThongTin(p, $"Khe hở cầu trục: đứng {hoMin:0} mm (≥ {qc.KheHoDinhToiThieu:0}), ngang {Math.Min(hoTrai, hoPhai):0} mm (≥ {qc.KheHoNgangToiThieu:0}); Hk = {hk:0}, B1 = {b1:0}.");
            }
        }

        // ───────────────────────────── ốp trang trí ─────────────────────────────

        private void DungOpTrangTri()
        {
            for (int n = 0; n < _kt.OpTrangTri.Count; n++)
            {
                var o = _kt.OpTrangTri[n];
                string p = $"kienTruc.opTrangTri[{n}]";
                var m = _mat.FirstOrDefault(x => x.Truc == o.Truc);
                if (m == null) { _tb.Loi(p + ".truc", $"Trục '{o.Truc}' không phải trục biên. Ốp trang trí đặt trên: {string.Join(", ", _mat.Select(x => x.Truc))}."); continue; }
                var ds = m.TheoX ? _l.TrucNgang : _l.TrucDoc;
                double s0 = m.TheoX ? -bc : -bc, s1 = m.TheoX ? L + bc : B + bc;
                if (o.TuTruc != null) { var t = ds.FirstOrDefault(x => x.Ten == o.TuTruc); if (t == null) { _tb.Loi(p + ".tuTruc", $"Không có trục '{o.TuTruc}' trên mặt {o.Truc}."); continue; } s0 = t.ToaDo; }
                if (o.DenTruc != null) { var t = ds.FirstOrDefault(x => x.Ten == o.DenTruc); if (t == null) { _tb.Loi(p + ".denTruc", $"Không có trục '{o.DenTruc}' trên mặt {o.Truc}."); continue; } s1 = t.ToaDo; }
                if (s1 <= s0 + 1) { _tb.Loi(p + ".denTruc", "Trục kết thúc phải nằm sau trục bắt đầu."); continue; }
                if (o.DenCao <= o.TuCao) { _tb.Loi(p + ".denCao", "Cao độ đỉnh vùng ốp phải lớn hơn cao độ chân."); continue; }
                if (o.DenCao > _kq.Mai.DinhMai) _tb.CanhBao(p + ".denCao", $"Vùng ốp cao tới {Cot3(o.DenCao)}, vượt đỉnh mái {Cot3(_kq.Mai.DinhMai)}.");
                _kq.OpTrangTri.Add(new OpTrangTriDinhVi { Truc = o.Truc, S0 = s0, S1 = s1, Z0 = o.TuCao, Z1 = o.DenCao, VatLieu = string.IsNullOrWhiteSpace(o.MaMau) ? o.VatLieu : $"{o.VatLieu}, mã màu {o.MaMau}" });
            }
        }
    }
}
