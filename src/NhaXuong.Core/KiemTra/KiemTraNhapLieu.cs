using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.KiemTra
{
    /// <summary>Kiểm tra dữ liệu nhập. Mỗi thông báo bằng tiếng Việt và chỉ rõ ô sai theo đường dẫn JSON.</summary>
    public static class KiemTraNhapLieu
    {
        public static DanhSachThongBao KiemTra(CongTrinh ct, QuyTacThietKe qt, QuyTacKienTruc? qkt = null)
        {
            var tb = new DanhSachThongBao();
            var gh = qt.GioiHanNhapLieu;

            if (!PhienBanSchema.HoTro.Contains(ct.SchemaVersion))
                tb.Loi("schemaVersion", $"Phiên bản schema '{ct.SchemaVersion}' chưa được hỗ trợ.");
            if (string.IsNullOrWhiteSpace(ct.ThongTin?.Ten))
                tb.Loi("thongTin.ten", "Chưa nhập tên công trình.");
            if (ct.ThongTin?.DiaDiem != null && !string.IsNullOrEmpty(ct.ThongTin.DiaDiem.VungGio) &&
                !System.Text.RegularExpressions.Regex.IsMatch(ct.ThongTin.DiaDiem.VungGio, "^(I|II|III|IV|V)-?[AB]?$"))
                tb.Loi("thongTin.diaDiem.vungGio", $"Vùng gió '{ct.ThongTin.DiaDiem.VungGio}' không đúng dạng của TCVN 2737 (I, II, III, IV, V kèm A/B, ví dụ \"II-B\").");

            var k = ct.KhoiNha;
            if (k == null) { tb.Loi("khoiNha", "Thiếu khai báo khối nhà."); return tb; }

            // Chiều dày tường bao → vị trí trục biên (trước khi chia nhịp, bước).
            if (ct.KienTruc?.ChieuCaoTuong?.DayTuongBao is double dayTb)
            {
                if (dayTb < 50 || dayTb > 500) tb.Loi("kienTruc.chieuCaoTuong.dayTuongBao", $"Chiều dày tường bao {DinhDang.Mm(dayTb)} ngoài phạm vi 50 – 500 mm.");
                else ChiaBuoc.ApDayTuongBao(ct);
            }

            // Chiều rộng nhà → tự chia nhịp đều (thay danh sách nhịp).
            if (k.ChieuRong is < 0)
            {
                tb.Loi("khoiNha.chieuRong", $"Chiều rộng nhà phải lớn hơn 0 (đang là {DinhDang.Mm(k.ChieuRong.Value)}).");
                return tb;
            }
            if (k.ChieuRong is double wn && wn > 0 && !TrongKhoangCanh(wn, "Chiều rộng nhà", "khoiNha.chieuRong", ct.LaNhaVanPhong ? QuyTacNhaVanPhong.HanhLangHep : gh.NhipMin, gh, tb)) return tb;
            if (ct.LaNhaVanPhong && k.LoaiKhung == LoaiKhung.ThepTienChe)
                tb.Loi("khoiNha.loaiKhung", "Nhà văn phòng đứng riêng hiện chỉ thiết kế được khung bê tông cốt thép. Đổi loại cột sang bê tông.");
            if (k.ChieuRong is double wv && wv > 0 && ct.LaNhaVanPhong)
            {
                double lui = QuyTac.ChiaBuoc.LuiTrucBien(k);
                k.Nhip = QuyTacNhaVanPhong.ChiaNhip(wv);
                tb.ThongTin("khoiNha.chieuRong", $"Chia chiều rộng {DinhDang.Met(wv)} thành {string.Join(" + ", k.Nhip.Select(DinhDang.Met))}, nhịp hẹp là hành lang.");
                k.Nhip[0] -= lui; k.Nhip[k.Nhip.Count - 1] -= lui;
            }
            else if (k.ChieuRong is double w && w > 0)
            {
                double mm = k.NhipMongMuon is double nm && nm > 0 ? nm
                    : k.LoaiKhung == LoaiKhung.ThepTienChe ? (k.LaNhieuTang ? 15000 : 24000) : 18000;
                k.Nhip = QuyTac.ChiaBuoc.ChiaDeu(w, mm, QuyTac.ChiaBuoc.LuiTrucBien(k)).Select(x => Math.Round(x)).ToList();
                tb.ThongTin("khoiNha.chieuRong", $"Chia chiều rộng {DinhDang.Met(w)} thành {k.Nhip.Count} nhịp × {DinhDang.Met(Math.Round(w / k.Nhip.Count))} (nhịp mong muốn {DinhDang.Met(mm)}).");
            }

            // Nhịp (nhà văn phòng có nhịp hành lang hẹp)
            double nhipMin = ct.LaNhaVanPhong ? QuyTacNhaVanPhong.HanhLangHep : gh.NhipMin;
            if (k.Nhip == null || k.Nhip.Count == 0)
                tb.Loi("khoiNha.nhip", "Chưa nhập nhịp. Ví dụ: \"nhip\": [24000].");
            else
                for (int i = 0; i < k.Nhip.Count; i++)
                {
                    double n = k.Nhip[i];
                    string p = $"khoiNha.nhip[{i}]";
                    if (n <= 0) tb.Loi(p, $"Nhịp phải lớn hơn 0 (đang là {DinhDang.Mm(n)}).");
                    else if (n < nhipMin || n > gh.NhipMax) tb.Loi(p, $"Nhịp {DinhDang.Met(n)} ngoài phạm vi cho phép {DinhDang.Met(nhipMin)} – {DinhDang.Met(gh.NhipMax)}. Kiểm tra lại đơn vị (phải nhập mm).");
                    else if (!ct.LaNhaVanPhong)
                    {
                        var md = qt.MoDunNhip.OrderBy(m => m.NhipToiDa).FirstOrDefault(m => n <= m.NhipToiDa);
                        // Nhịp biên của nhà nhập theo phủ bì: xét mô đun theo nhịp danh nghĩa.
                        double dn = n + QuyTac.ChiaBuoc.LuiTrucBien(k) * ((i == 0 ? 1 : 0) + (i == k.Nhip.Count - 1 ? 1 : 0));
                        if (md != null && !ChiaBuoc.LaBoiSo(dn, md.BoiSo))
                            tb.CanhBao(p, $"Nhịp {DinhDang.Met(dn)} không là bội số {DinhDang.Met(md.BoiSo)} ({md.Nguon}).");
                    }
                }

            if (!tb.CoLoi && k.ChieuRong is not > 0) TrongKhoangCanh(k.Nhip!.Sum(), "Tổng các nhịp", "khoiNha.nhip", 0, gh, tb);

            // Bước cột
            bool coBuoc = k.BuocCot != null && k.BuocCot.Count > 0;
            bool coChia = k.ChiaBuoc != null;
            if (coBuoc && coChia)
                tb.Loi("khoiNha.buocCot", "Chỉ nhập một trong hai: \"buocCot\" (danh sách bước) hoặc \"chiaBuoc\" (tổng chiều dài + bước mong muốn).");
            else if (!coBuoc && !coChia)
                tb.Loi("khoiNha.buocCot", "Chưa nhập bước cột. Nhập \"buocCot\": [6000, 6000, …] hoặc \"chiaBuoc\": { \"chieuDaiTong\": 72000, \"buocMongMuon\": 6000 }.");
            else if (coBuoc)
            {
                for (int i = 0; i < k.BuocCot!.Count; i++)
                    KiemTraBuoc(k.BuocCot[i], $"khoiNha.buocCot[{i}]", gh, tb);
                TrongKhoangCanh(k.BuocCot.Sum(), "Tổng các bước cột", "khoiNha.buocCot", 0, gh, tb);
            }
            else
            {
                if (k.ChiaBuoc!.ChieuDaiTong <= 0) tb.Loi("khoiNha.chiaBuoc.chieuDaiTong", $"Tổng chiều dài phải lớn hơn 0 (đang là {DinhDang.Mm(k.ChiaBuoc.ChieuDaiTong)}).");
                else TrongKhoangCanh(k.ChiaBuoc.ChieuDaiTong, "Tổng chiều dài", "khoiNha.chiaBuoc.chieuDaiTong", gh.BuocMin, gh, tb);
                if (k.ChiaBuoc.BuocMongMuon <= 0) tb.Loi("khoiNha.chiaBuoc.buocMongMuon", $"Bước mong muốn phải lớn hơn 0 (đang là {DinhDang.Mm(k.ChiaBuoc.BuocMongMuon)}).");
                else KiemTraBuoc(k.ChiaBuoc.BuocMongMuon, "khoiNha.chiaBuoc.buocMongMuon", gh, tb);
            }

            // Chiều cao tường theo loại
            if (ct.KienTruc?.ChieuCaoTuong is { } cao)
            {
                const string pc = "kienTruc.chieuCaoTuong.";
                if (cao.TuongBao is < 0) tb.Loi(pc + "tuongBao", "Chiều cao phần xây tường bao phải từ 0 trở lên (0 = không xây).");
                if (cao.DayTamTuongBao is <= 0) tb.Loi(pc + "dayTamTuongBao", "Chiều dày tấm bao che phải lớn hơn 0 mm.");
                foreach (var (o, v) in new (string, double?)[] { ("vachNgan", cao.VachNgan), ("vanPhong", cao.VanPhong), ("buongThang", cao.BuongThang), ("tuongThap", cao.TuongThap), ("lanCan", cao.LanCan), ("thuHoi", cao.ThuHoi) })
                    if (v is <= 0) tb.Loi(pc + o, "Chiều cao tường phải lớn hơn 0 mm.");
                if (cao.ChanMaiVanPhong < 0) tb.Loi(pc + "chanMaiVanPhong", "Chiều cao tường chắn mái phải từ 0 trở lên.");
            }

            // Cao độ, mái
            if (k.CaoDoDinhCot <= 0) tb.Loi("khoiNha.caoDoDinhCot", "Chưa nhập cao độ đỉnh cột (mm, lớn hơn 0).");
            else if (k.CaoDoDinhCot < gh.CaoDoDinhCotMin || k.CaoDoDinhCot > gh.CaoDoDinhCotMax)
                tb.Loi("khoiNha.caoDoDinhCot", $"Cao độ đỉnh cột {DinhDang.Met(k.CaoDoDinhCot)} ngoài phạm vi {DinhDang.Met(gh.CaoDoDinhCotMin)} – {DinhDang.Met(gh.CaoDoDinhCotMax)}.");
            if (k.DoDocMai < gh.DoDocMaiMin || k.DoDocMai > gh.DoDocMaiMax)
                tb.Loi("khoiNha.doDocMai", $"Độ dốc mái {k.DoDocMai}% ngoài phạm vi {gh.DoDocMaiMin}% – {gh.DoDocMaiMax}%.");
            else if (k.DoDocMai < gh.DoDocMaiKhuyenNghiMin || k.DoDocMai > gh.DoDocMaiKhuyenNghiMax)
                tb.CanhBao("khoiNha.doDocMai", $"Độ dốc mái {k.DoDocMai}% ngoài khoảng hay dùng {gh.DoDocMaiKhuyenNghiMin}% – {gh.DoDocMaiKhuyenNghiMax}%.");
            if (k.BuocCotHoiToiDa is double bh && bh <= 0)
                tb.Loi("khoiNha.buocCotHoiToiDa", "Bước cột hồi phải lớn hơn 0.");
            if (k.BaoChe != null && k.BaoChe.MepNgoaiDenTruc < 0)
                tb.Loi("khoiNha.baoChe.mepNgoaiDenTruc", "Khoảng cách mép ngoài bao che đến trục không được âm.");

            // Xưởng, văn phòng nhiều tầng
            if (k.NhieuTang is { } nt)
            {
                const string pn = "khoiNha.nhieuTang.";
                if (nt.SoTang < 1) tb.Loi(pn + "soTang", $"Số tầng phải từ 1 trở lên (đang là {nt.SoTang}).");
                foreach (var (o, ten, v, ca0) in new[] { ("hoatTaiSan", "Hoạt tải sàn", nt.HoatTaiSan, false), ("tinhTaiThem", "Tải thiết bị, tường ngăn thêm trên sàn", nt.TinhTaiThem, true), ("loiLenCao.hoatTaiDoc", "Hoạt tải dốc xe", nt.LoiLenCao?.HoatTaiDoc, false) })
                    if (v is double q && (q < 0 || q == 0 && !ca0 || q > gh.HoatTaiSanMax))
                        tb.Loi(pn + o, $"{ten} {DinhDang.So(q)} kN/m² ngoài phạm vi {(ca0 ? "từ 0" : "lớn hơn 0")} đến {DinhDang.So(gh.HoatTaiSanMax)} kN/m². Kiểm tra lại đơn vị (1 kN/m² ≈ 100 kg/m²).");
            }
            KiemTraCaoTran(ct, (qkt ?? QuyTacKienTruc.MacDinh()).Tran, tb);
            if (ct.KetCau?.DiaChat is { } dat)
            {
                if (dat.SucChiuTai is < 0) tb.Loi("ketCau.diaChat.sucChiuTai", "Sức chịu tải nền R phải lớn hơn 0 (kPa), hoặc để trống.");
                if (dat.ChieuSauChonMong is <= 0) tb.Loi("ketCau.diaChat.chieuSauChonMong", "Chiều sâu chôn móng phải lớn hơn 0 (mm), hoặc để trống.");
            }

            if (tb.CoLoi) return tb; // Không dựng được lưới để kiểm tra tham chiếu trục.

            var buoc = coBuoc ? k.BuocCot! : ChiaBuoc.TuDong(ct, qt, qkt);
            var luoiChinh = LuoiTruc.Dung(buoc, k.Nhip!);

            // Trục phụ
            for (int i = 0; i < k.TrucPhu.Count; i++)
            {
                var tp = k.TrucPhu[i];
                string p = $"khoiNha.trucPhu[{i}]";
                var ds = tp.Phuong == PhuongTruc.Ngang ? luoiChinh.TrucNgang : luoiChinh.TrucDoc;
                var chinh = ds.FirstOrDefault(t => t.Ten == tp.SauTruc);
                if (chinh == null)
                {
                    tb.Loi(p + ".sauTruc", $"Không có trục {(tp.Phuong == PhuongTruc.Ngang ? "ngang" : "dọc")} '{tp.SauTruc}'. Các trục hiện có: {string.Join(", ", ds.Select(t => t.Ten))}.");
                    continue;
                }
                var ke = ds.FirstOrDefault(t => t.ChiSoChinh == chinh.ChiSoChinh + 1);
                if (ke == null) { tb.Loi(p + ".sauTruc", $"Trục '{tp.SauTruc}' là trục cuối cùng, không đặt trục phụ phía sau được."); continue; }
                double kc = ke.ToaDo - chinh.ToaDo;
                if (tp.KhoangCach <= 0 || tp.KhoangCach >= kc)
                    tb.Loi(p + ".khoangCach", $"Khoảng cách trục phụ phải nằm trong khoảng 0 – {DinhDang.Mm(kc)} (giữa trục {chinh.Ten} và {ke.Ten}), đang là {DinhDang.Mm(tp.KhoangCach)}.");
            }
            var trungTp = k.TrucPhu.GroupBy(t => (t.Phuong, t.SauTruc, t.KhoangCach)).Where(g => g.Count() > 1);
            foreach (var g in trungTp) tb.Loi("khoiNha.trucPhu", $"Trục phụ sau trục '{g.Key.SauTruc}' cách {DinhDang.Mm(g.Key.KhoangCach)} bị khai báo trùng.");
            if (tb.CoLoi) return tb;

            var luoi = LuoiTruc.Dung(buoc, k.Nhip!, k.TrucPhu);

            // Khe nhiệt khai báo
            if (k.KheNhiet != null)
            {
                if (k.KheNhiet.BeRong <= 0) tb.Loi("khoiNha.kheNhiet.beRong", "Bề rộng khe nhiệt phải lớn hơn 0.");
                if (k.KheNhiet.CheDo == CheDoKheNhiet.TheoKhaiBao)
                {
                    if (k.KheNhiet.TaiTruc.Count == 0) tb.Loi("khoiNha.kheNhiet.taiTruc", "Chế độ TheoKhaiBao cần ít nhất một trục đặt khe nhiệt.");
                    var chinhNgang = luoi.TrucNgangChinh.ToList();
                    for (int i = 0; i < k.KheNhiet.TaiTruc.Count; i++)
                    {
                        var ten = k.KheNhiet.TaiTruc[i];
                        var t = chinhNgang.FindIndex(x => x.Ten == ten);
                        if (t < 0) tb.Loi($"khoiNha.kheNhiet.taiTruc[{i}]", $"Không có trục ngang chính '{ten}'.");
                        else if (t == 0 || t == chinhNgang.Count - 1) tb.Loi($"khoiNha.kheNhiet.taiTruc[{i}]", $"Không đặt khe nhiệt tại trục hồi '{ten}'.");
                    }
                }
            }

            // Cầu trục
            for (int i = 0; i < ct.CauTruc.Count; i++)
            {
                var c = ct.CauTruc[i];
                string p = $"cauTruc[{i}]";
                if (c.Nhip < 1 || c.Nhip > k.Nhip!.Count) { tb.Loi(p + ".nhip", $"Nhịp đặt cầu trục phải từ 1 đến {k.Nhip!.Count}, đang là {c.Nhip}."); continue; }
                if (c.SoLuong < 1) tb.Loi(p + ".soLuong", "Số lượng cầu trục phải từ 1 trở lên.");
                else if (c.SoLuong > gh.SoCauTrucMotNhipMax) tb.CanhBao(p + ".soLuong", $"{c.SoLuong} cầu trục trong một nhịp là bất thường (thường không quá {gh.SoCauTrucMotNhipMax}); kiểm tra lại số nhập.");
                if (c.SucNang <= 0) tb.Loi(p + ".sucNang", "Sức nâng phải lớn hơn 0 (tấn).");
                else if (c.SucNang > gh.SucNangCauTrucMax) tb.CanhBao(p + ".sucNang", $"Sức nâng {DinhDang.So(c.SucNang)} tấn lớn hơn mức {DinhDang.So(gh.SucNangCauTrucMax)} tấn mà bảng ray, bảng cầu trục của phần mềm có số liệu. Kiểm tra lại số nhập (đơn vị tấn); cầu trục lớn hơn phải tính riêng theo số liệu của hãng.");
                if (c.TimRayDenTruc < 0) tb.Loi(p + ".timRayDenTruc", "Khoảng cách tim ray đến trục không được âm.");
                double nhip = k.Nhip![c.Nhip - 1];
                double lkDung = nhip - 2 * c.TimRayDenTruc;
                if (c.NhipCauTruc <= 0) tb.Loi(p + ".nhipCauTruc", $"Chưa nhập nhịp cầu trục Lk (mm). Với λ = {c.TimRayDenTruc:0} mm thì Lk = {lkDung:0} mm.");
                else if (Math.Abs(c.NhipCauTruc - lkDung) > 1)
                    tb.CanhBao(p + ".nhipCauTruc", $"Nhịp cầu trục {DinhDang.Mm(c.NhipCauTruc)} không khớp nhịp nhà {DinhDang.Mm(nhip)} − 2λ ({DinhDang.Mm(lkDung)}).");
                if (c.CaoDoDinhRay <= 0) tb.Loi(p + ".caoDoDinhRay", "Chưa nhập cao độ đỉnh ray (mm).");
                else if (c.CaoDoDinhRay >= k.CaoDoDinhCot) tb.Loi(p + ".caoDoDinhRay", $"Cao độ đỉnh ray {DinhDang.Met(c.CaoDoDinhRay)} phải thấp hơn cao độ đỉnh cột {DinhDang.Met(k.CaoDoDinhCot)}.");
                else if (k.CaoDoDinhCot - c.CaoDoDinhRay < gh.KhoangHoDinhRayDenDinhCotMin)
                    tb.CanhBao(p + ".caoDoDinhRay", $"Đỉnh ray chỉ thấp hơn đỉnh cột {DinhDang.Mm(k.CaoDoDinhCot - c.CaoDoDinhRay)}, nhỏ hơn {DinhDang.Mm(gh.KhoangHoDinhRayDenDinhCotMin)}: kiểm tra chiều cao cầu trục và khe hở an toàn.");
                if (c.VaiCot != null && (c.VaiCot.ChieuCao <= 0 || c.VaiCot.ChieuDaiConson <= 0))
                    tb.Loi(p + ".vaiCot", "Kích thước vai cột phải lớn hơn 0.");
            }

            // Khối văn phòng
            var vp = ct.KhoiVanPhong;
            if (vp != null)
            {
                // Nhập dài / rộng văn phòng: tự tìm trục kết thúc gần nhất (văn phòng trong xưởng nằm giữa các trục).
                Truc? Chot(List<Truc> ds, ref string tu, double? kt, string oTu, string oDen, string loai)
                {
                    if (kt is not double d || d <= 0) return null;
                    if (string.IsNullOrWhiteSpace(tu) && ds.Count > 0) tu = ds[0].Ten;
                    string tuTen = tu;
                    var a0 = ds.FirstOrDefault(t => t.Ten == tuTen);
                    if (a0 == null) return null;
                    var b0 = ds.Where(t => t.ToaDo > a0.ToaDo + 1).OrderBy(t => Math.Abs(t.ToaDo - a0.ToaDo - d)).FirstOrDefault();
                    if (b0 == null) { tb.Loi("khoiVanPhong." + oTu, $"Sau trục {loai} '{tu}' không còn trục nào để đặt văn phòng."); return null; }
                    double thuc = b0.ToaDo - a0.ToaDo;
                    if (Math.Abs(thuc - d) > 1)
                        tb.CanhBao("khoiVanPhong." + oDen, $"Văn phòng {(loai == "ngang" ? "dài" : "rộng")} {DinhDang.Met(d)} được làm tròn theo trục: {tu} → {b0.Ten} = {DinhDang.Met(thuc)}.");
                    return b0;
                }
                // Trục còn trống (vừa tích "có khối văn phòng"): mặc định từ trục đầu, rộng một ô lưới, để vẽ được ngay.
                var dsN = luoi.TrucNgang.ToList(); var dsD = luoi.TrucDoc.ToList();
                if (string.IsNullOrWhiteSpace(vp.TuTrucNgang) && dsN.Count > 0) vp.TuTrucNgang = dsN[0].Ten;
                if (string.IsNullOrWhiteSpace(vp.TuTrucDoc) && dsD.Count > 0) vp.TuTrucDoc = dsD[0].Ten;
                if (string.IsNullOrWhiteSpace(vp.DenTrucNgang) && vp.Dai is not > 0) { int j = dsN.FindIndex(t => t.Ten == vp.TuTrucNgang); if (j >= 0 && j + 1 < dsN.Count) vp.DenTrucNgang = dsN[j + 1].Ten; }
                if (string.IsNullOrWhiteSpace(vp.DenTrucDoc) && vp.Rong is not > 0) { int j = dsD.FindIndex(t => t.Ten == vp.TuTrucDoc); if (j >= 0 && j + 1 < dsD.Count) vp.DenTrucDoc = dsD[j + 1].Ten; }
                // Ngoài xưởng: chỉ chốt trục dọc theo mặt ghép; chiều còn lại là chiều sâu khối văn phòng (trục riêng V1, V2…).
                bool ngoai = vp.LaNgoaiXuong(), hoi = vp.MatGhep is MatGhepVanPhong.HoiDau or MatGhepVanPhong.HoiCuoi;
                bool chotN = !ngoai || !hoi, chotD = !ngoai || hoi;
                string tuN = vp.TuTrucNgang, tuD = vp.TuTrucDoc;
                var dn = chotN ? Chot(luoi.TrucNgang.ToList(), ref tuN, vp.Dai, "tuTrucNgang", "dai", "ngang") : null;
                if (dn != null) { vp.TuTrucNgang = tuN; vp.DenTrucNgang = dn.Ten; }
                var dd = chotD ? Chot(luoi.TrucDoc.ToList(), ref tuD, vp.Rong, "tuTrucDoc", "rong", "dọc") : null;
                if (dd != null) { vp.TuTrucDoc = tuD; vp.DenTrucDoc = dd.Ten; }
                if (ngoai)
                {
                    double sau = (hoi ? vp.Dai : vp.Rong) ?? VungVanPhong.SauMacDinh;
                    tb.ThongTin("khoiVanPhong.viTri", $"Văn phòng ngoài xưởng ghép {(vp.MatGhep switch { MatGhepVanPhong.MatSau => "mặt sau", MatGhepVanPhong.HoiDau => "hồi đầu", MatGhepVanPhong.HoiCuoi => "hồi cuối", _ => "mặt trước" })}, sâu {DinhDang.Met(sau)}, tách xưởng bằng khe lún {DinhDang.Mm(vp.KheLun)}.");
                    if (sau < 4000) tb.CanhBao("khoiVanPhong." + (hoi ? "dai" : "rong"), $"Văn phòng ngoài xưởng sâu {DinhDang.Met(sau)} quá hẹp; nên từ 6 m trở lên.");
                }

                void TrucCo(string ten, IEnumerable<Truc> ds, string o, string loai)
                {
                    if (ds.All(t => t.Ten != ten)) tb.Loi("khoiVanPhong." + o, $"Không có trục {loai} '{ten}'. Các trục hiện có: {string.Join(", ", ds.Select(t => t.Ten))}.");
                }
                if (chotN) TrucCo(vp.TuTrucNgang, luoi.TrucNgang, "tuTrucNgang", "ngang");
                if (chotN) TrucCo(vp.DenTrucNgang, luoi.TrucNgang, "denTrucNgang", "ngang");
                if (chotD) TrucCo(vp.TuTrucDoc, luoi.TrucDoc, "tuTrucDoc", "dọc");
                if (chotD) TrucCo(vp.DenTrucDoc, luoi.TrucDoc, "denTrucDoc", "dọc");
                var a = luoi.Tim(vp.TuTrucNgang); var b = luoi.Tim(vp.DenTrucNgang);
                if (chotN && a != null && b != null && a.ToaDo >= b.ToaDo) tb.Loi("khoiVanPhong.denTrucNgang", $"Trục kết thúc '{vp.DenTrucNgang}' phải nằm sau trục bắt đầu '{vp.TuTrucNgang}'.");
                a = luoi.Tim(vp.TuTrucDoc); b = luoi.Tim(vp.DenTrucDoc);
                if (chotD && a != null && b != null && a.ToaDo >= b.ToaDo) tb.Loi("khoiVanPhong.denTrucDoc", $"Trục kết thúc '{vp.DenTrucDoc}' phải nằm sau trục bắt đầu '{vp.TuTrucDoc}'.");
                if (vp.SoTang < 1 || vp.SoTang > gh.SoTangVanPhongMax) tb.Loi("khoiVanPhong.soTang", $"Số tầng văn phòng phải từ 1 đến {gh.SoTangVanPhongMax}.");
                if (vp.ChieuCaoTang == null || vp.ChieuCaoTang.Count == 0) tb.Loi("khoiVanPhong.chieuCaoTang", "Chưa nhập chiều cao tầng.");
                else
                {
                    if (vp.ChieuCaoTang.Count != 1 && vp.ChieuCaoTang.Count != vp.SoTang)
                        tb.Loi("khoiVanPhong.chieuCaoTang", $"Nhập 1 giá trị dùng chung hoặc đủ {vp.SoTang} giá trị cho {vp.SoTang} tầng (đang có {vp.ChieuCaoTang.Count}).");
                    for (int i = 0; i < vp.ChieuCaoTang.Count; i++)
                        if (vp.ChieuCaoTang[i] < 2400 || vp.ChieuCaoTang[i] > 6000)
                            tb.Loi($"khoiVanPhong.chieuCaoTang[{i}]", $"Chiều cao tầng {DinhDang.Met(vp.ChieuCaoTang[i])} ngoài phạm vi 2,4 – 6 m.");
                    double tong = vp.ChieuCaoTang.Count == 1 ? vp.ChieuCaoTang[0] * vp.SoTang : vp.ChieuCaoTang.Sum();
                    if (!tb.CoLoi && !vp.LaNgoaiXuong() && tong > k.CaoDoDinhCot)
                        tb.CanhBao("khoiVanPhong.chieuCaoTang", $"Tổng chiều cao văn phòng {DinhDang.Met(tong)} vượt cao độ đỉnh cột xưởng {DinhDang.Met(k.CaoDoDinhCot)}.");
                }
            }
            return tb;
        }

        /// <summary>
        /// Cao trần nhập: xét ngay trên số nhập, kể cả khi nhà chưa có phòng nào hoặc chưa chọn loại trần (lúc đó phần bố trí trần không đọc tới số này).
        /// Trần đang dùng mà thấp hơn mức đi lại được là lỗi; còn lại là cảnh báo.
        /// </summary>
        private static void KiemTraCaoTran(CongTrinh ct, QuyTacTran q, DanhSachThongBao tb)
        {
            if (ct.KienTruc?.Tran is not { } tr) return;
            var k = ct.KhoiNha;
            // Tầng cao nhất mà phòng có thể nằm: tầng xưởng, tầng văn phòng; nhà một tầng lấy tới đỉnh cột.
            double CaoTang(int? tang)
            {
                var ds = new List<double>();
                if (ct.KhoiVanPhong is { SoTang: > 0 and < 100, ChieuCaoTang: not null } vp)
                    ds.AddRange(Enumerable.Range(1, vp.SoTang).Where(t => tang is null || t == tang).Select(vp.CaoTang));
                if (k.NhieuTang is { SoTang: > 1 and < 100, ChieuCaoTang: not null } nt)
                    ds.AddRange(Enumerable.Range(1, nt.SoTang).Where(t => tang is null || t == tang).Select(nt.CaoTang));
                else if (tang is null or 1) ds.Add(k.CaoDoDinhCot);
                return ds.DefaultIfEmpty(0).Max();
            }
            void Xet(double? cao, string p, string ten, int? tang, bool dung)
            {
                if (cao is not double c) return;
                double h = CaoTang(tang);
                if (c < q.CaoToiThieu)
                {
                    string loi = $"{ten} {DinhDang.Mm(c)} thấp hơn mức tối thiểu {DinhDang.Mm(q.CaoToiThieu)}. Nhập khoảng cách từ mặt sàn lên trần, đơn vị mm (ví dụ {DinhDang.Mm(q.CaoMacDinh)}), hoặc để trống để phần mềm tự chọn.";
                    if (dung && c < q.CaoDiLaiMin) tb.Loi(p, loi); else tb.CanhBao(p, loi);
                }
                else if (h > 0 && c >= h)
                    tb.CanhBao(p, $"{ten} {DinhDang.Mm(c)} cao hơn chiều cao {(tang is int t ? $"tầng {t}" : "tầng")} {DinhDang.Mm(h)}. Phần mềm sẽ hạ trần xuống dưới dầm; kiểm tra lại số nhập.");
            }
            bool chung = tr.Loai != LoaiTran.Khong;
            Xet(tr.Cao, "kienTruc.tran.cao", "Cao trần phòng", null, chung);
            Xet(tr.CaoWc, "kienTruc.tran.caoWc", "Cao trần vệ sinh", null, chung && tr.Wc != LoaiTran.Khong);
            for (int i = 0; i < tr.Phong.Count; i++)
                Xet(tr.Phong[i].Cao, $"kienTruc.tran.phong[{i}].cao", $"Cao trần phòng \"{tr.Phong[i].Ten}\"", tr.Phong[i].Tang, (tr.Phong[i].Loai ?? tr.Loai) != LoaiTran.Khong);
        }

        private static bool TrongKhoangCanh(double v, string ten, string p, double min, GioiHanNhapLieu gh, DanhSachThongBao tb)
        {
            if (v >= min && v <= gh.CanhNhaMax) return true;
            tb.Loi(p, $"{ten} {DinhDang.Met(v)} ngoài phạm vi {DinhDang.Met(min)} – {DinhDang.Met(gh.CanhNhaMax)}. Kiểm tra lại đơn vị (phải nhập mm){(v > gh.CanhNhaMax ? "; nhà dài hơn thì tách thành nhiều nhà" : "")}.");
            return false;
        }

        private static void KiemTraBuoc(double b, string p, GioiHanNhapLieu gh, DanhSachThongBao tb)
        {
            if (b <= 0) tb.Loi(p, $"Bước cột phải lớn hơn 0 (đang là {DinhDang.Mm(b)}).");
            else if (b < gh.BuocMin || b > gh.BuocMax) tb.Loi(p, $"Bước cột {DinhDang.Met(b)} ngoài phạm vi {DinhDang.Met(gh.BuocMin)} – {DinhDang.Met(gh.BuocMax)}. Kiểm tra lại đơn vị (phải nhập mm).");
        }
    }
}
